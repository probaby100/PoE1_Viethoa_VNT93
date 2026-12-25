using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace PoEVietHoa
{
    /// <summary>
    /// Pure-C# Unity 2019.4.41f1 AssetBundle (UnityFS v7 + SerializedFile v21) runtime builder
    /// for loading custom user-dropped .ttf/.otf font folders via AssetBundle.LoadFromMemory().
    ///
    /// Why this exists:
    /// In Unity 2019.4.41f1 Standalone Player (verified in UnityPlayer.dll CreateFontFromPath_impl),
    /// new UnityEngine.Font(filePath) leaves m_ConvertCase=0 (non-dynamic) with m_DefaultMaterial=null,
    /// producing blank text in NGUI and IMGUI. Wrapping raw TTF/OTF bytes inside a valid Unity 2019.4.41f1
    /// ClassID 128 Font (m_ConvertCase=-2) + ClassID 21 Material (GUI/Text Shader) + ClassID 28 Texture2D
    /// produces a real Unity FreeType dynamic Font with valid material, texture atlas, and full Unicode support.
    /// </summary>
    public static class UnityFontBundleBuilder
    {
        private const string UnityVersion = "2019.4.41f1";
        private const string UnityPlayerVersion = "5.x.x";
        private const uint UnityFSVersion = 7u;
        private const uint SerializedFileVersion = 21u;
        private const int TargetPlatformWin64 = 19;
        private const long GuiTextShaderPathId = 10101L;
        private const string DefaultResourcesPath = "library/unity default resources";

        private static readonly byte[] s_DefaultResourcesGuid = new byte[]
        {
            0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
            0x0E, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
        };

        // Exact 136-byte Font Material template from Unity 2019.4.41f1 (sharedassets12.assets)
        // m_Shader PPtr<Shader> at offset 20; _MainTex PPtr<Texture> at offset 72.
        private const string MaterialTemplate136B_B64 =
            "DQAAAEZvbnQgTWF0ZXJpYWwAAAACAAAAdScAAAAAAAAAAAAABAAAAAAAAAD/////AAAAAAAAAAABAAAACAAAAF9NYWluVGV4" +
            "AAAAACYAAAAAAAAAAACAPwAAgD8AAAAAAAAAAAAAAAABAAAABgAAAF9Db2xvcgAAAACAPwAAgD8AAIA/AACAPw==";
        private const int MaterialShaderPPtrOffset = 20;
        private const int MaterialMainTexPPtrOffset = 72;

        // Exact 108-byte empty dynamic Font Texture2D template from Unity 2019.4.41f1 (sharedassets12.assets)
        private const string TextureTemplate108B_B64 =
            "DAAAAEZvbnQgVGV4dHVyZQQAAAAAAAAAAAAAAAAAAAAAAAAABAAAAAEAAAAAAAAAAAAAAAAAAAACAAAAAQAAAAEAAAAAAAAA" +
            "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA";

        // Exact Unity 2019.4.41f1 SerializedFile v21 TypeTree blobs (ClassID + flags + OldTypeHash + 32B nodes + string buffer + depCount=0)
        private const string TypeTree142_AssetBundle_B64 =
            "jgAAAAD//5faX0aI5FpXyLQtT0JJcpc6AAAA8gAAAAMAAAAAAAAANwAAgP////8AAAAAAIAAAAAAAAAAAAAAAQABAEgDAICr" +
            "AQCA/////wEAAAABgAgAAAAAAAAAAAABAAIBMQAAgDEAAID/////AgAAAAFACAAAAAAAAAAAAAEAAwDeAACAGwMAgAQAAAAD" +
            "AAAAAQAIAAAAAAAAAAAAAQADAFEAAIBqAACAAQAAAAQAAAABAAgAAAAAAAAAAAABAAEA1QMAgAwAAAD/////BQAAAACAAAAA" +
            "AAAAAAAAAAEAAgExAACAMQAAgP////8GAAAAAEAAAAAAAAAAAAAAAQADAN4AAIAbAwCABAAAAAcAAAAAAAAAAAAAAAAAAAAB" +
            "AAMAeQIAgGoAAIAMAAAACAAAAAAAAAAAAAAAAAAAAAEABADeAACAGwAAAAQAAAAJAAAAAQCAAAAAAAAAAAAAAQAEAC4DAIAk" +
            "AAAACAAAAAoAAAABAIAAAAAAAAAAAAABAAEA8QAAgC0AAAD/////CwAAAACAAAAAAAAAAAAAAAEAAgExAACAMQAAgP////8M" +
            "AAAAAIAAAAAAAAAAAAAAAQADAN4AAIAbAwCABAAAAA0AAAAAAAAAAAAAAAAAAAABAAMAHwIAgGoAAID/////DgAAAACAAAAA" +
            "AAAAAAAAAAEABABIAwCAmwAAgP////8PAAAAAIAAAAAAAAAAAAAAAQAFATEAAIAxAACA/////xAAAAABQAAAAAAAAAAAAAAB" +
            "AAYA3gAAgBsDAIAEAAAAEQAAAAEAAAAAAAAAAAAAAAEABgBRAACAagAAgAEAAAASAAAAAQAAAAAAAAAAAAAAAQAEADkAAAAK" +
            "AwCAFAAAABMAAAAAAAAAAAAAAAAAAAABAAUA3gAAgEMAAAAEAAAAFAAAAAAAAAAAAAAAAAAAAAEABQDeAACAUAAAAAQAAAAV" +
            "AAAAAAAAAAAAAAAAAAAAAQAFAHkCAIBcAAAADAAAABYAAAAAAAAAAAAAAAAAAAABAAYA3gAAgBsAAAAEAAAAFwAAAAEAgAAA" +
            "AAAAAAAAAAEABgAuAwCAJAAAAAgAAAAYAAAAAQCAAAAAAAAAAAAAAQABADkAAABiAAAAFAAAABkAAAAAAAAAAAAAAAAAAAAB" +
            "AAIA3gAAgEMAAAAEAAAAGgAAAAAAAAAAAAAAAAAAAAEAAgDeAACAUAAAAAQAAAAbAAAAAAAAAAAAAAAAAAAAAQACAHkCAIBc" +
            "AAAADAAAABwAAAAAAAAAAAAAAAAAAAABAAMA3gAAgBsAAAAEAAAAHQAAAAEAgAAAAAAAAAAAAAEAAwAuAwCAJAAAAAgAAAAe" +
            "AAAAAQCAAAAAAAAAAAAAAQABAKYDAIBuAAAABAAAAB8AAAAAAAAAAAAAAAAAAAABAAEASAMAgIUAAAD/////IAAAAACAAAAA" +
            "AAAAAAAAAAEAAgExAACAMQAAgP////8hAAAAAUAAAAAAAAAAAAAAAQADAN4AAIAbAwCABAAAACIAAAABAAAAAAAAAAAAAAAB" +
            "AAMAUQAAgGoAAIABAAAAIwAAAAEAAAAAAAAAAAAAAAEAAQDVAwCAlwAAAP////8kAAAAAIAAAAAAAAAAAAAAAQACATEAAIAx" +
            "AACA/////yUAAAAAwAAAAAAAAAAAAAABAAMA3gAAgBsDAIAEAAAAJgAAAAAAAAAAAAAAAAAAAAEAAwBIAwCAagAAgP////8n" +
            "AAAAAIAAAAAAAAAAAAAAAQAEATEAAIAxAACA/////ygAAAABQAAAAAAAAAAAAAABAAUA3gAAgBsDAIAEAAAAKQAAAAEAAAAA" +
            "AAAAAAAAAAEABQBRAACAagAAgAEAAAAqAAAAAQAAAAAAAAAAAAAAAQABAEwAAICmAAAAAQAAACsAAAAAQAAAAAAAAAAAAAAB" +
            "AAEA3gAAgMMAAAAEAAAALAAAAAAAAAAAAAAAAAAAAAEAAQDeAACA2AAAAAQAAAAtAAAAAAAAAAAAAAAAAAAAAQABAPEAAIDk" +
            "AAAA/////y4AAAAAgAAAAAAAAAAAAAABAAIBMQAAgDEAAID/////LwAAAACAAAAAAAAAAAAAAAEAAwDeAACAGwMAgAQAAAAw" +
            "AAAAAAAAAAAAAAAAAAAAAQADAB8CAIBqAACA/////zEAAAAAgAAAAAAAAAAAAAABAAQASAMAgJsAAID/////MgAAAACAAAAA" +
            "AAAAAAAAAAEABQExAACAMQAAgP////8zAAAAAUAAAAAAAAAAAAAAAQAGAN4AAIAbAwCABAAAADQAAAABAAAAAAAAAAAAAAAB" +
            "AAYAUQAAgGoAAIABAAAANQAAAAEAAAAAAAAAAAAAAAEABABIAwCACgMAgP////82AAAAAIAAAAAAAAAAAAAAAQAFATEAAIAx" +
            "AACA/////zcAAAABQAAAAAAAAAAAAAABAAYA3gAAgBsDAIAEAAAAOAAAAAEAAAAAAAAAAAAAAAEABgBRAACAagAAgAEAAAA5" +
            "AAAAAQAAAAAAAAAAAAAAQXNzZXRCdW5kbGUAbV9QcmVsb2FkVGFibGUAbV9GaWxlSUQAbV9QYXRoSUQAbV9Db250YWluZXIA" +
            "QXNzZXRJbmZvAHByZWxvYWRJbmRleABwcmVsb2FkU2l6ZQBhc3NldABtX01haW5Bc3NldABtX1J1bnRpbWVDb21wYXRpYmls" +
            "aXR5AG1fQXNzZXRCdW5kbGVOYW1lAG1fRGVwZW5kZW5jaWVzAG1fSXNTdHJlYW1lZFNjZW5lQXNzZXRCdW5kbGUAbV9FeHBs" +
            "aWNpdERhdGFMYXlvdXQAbV9QYXRoRmxhZ3MAbV9TY2VuZUhhc2hlcwAAAAAA";

        private const string TypeTree128_Font_B64 =
            "gAAAAAD//2oVUyIiaJJovIoUj06E56tDAAAAowEAAAUAAACnAACANwAAgP////8AAAAAAIAAAAAAAAAAAAAAAQABAEgDAICr" +
            "AQCA/////wEAAAABgAgAAAAAAAAAAAABAAIBMQAAgDEAAID/////AgAAAAFACAAAAAAAAAAAAAEAAwDeAACAGwMAgAQAAAAD" +
            "AAAAAQAIAAAAAAAAAAAAAQADAFEAAIBqAACAAQAAAAQAAAABAAgAAAAAAAAAAAABAAEAoQAAgAAAAAAEAAAABQAAAAAAAAAA" +
            "AAAAAAAAAAEAAQBFAgCADgAAAAwAAAAGAAAAAAAAAAAAAAAAAAAAAQACAN4AAIAgAAAABAAAAAcAAAABAIAAAAAAAAAAAAAB" +
            "AAIALgMAgCkAAAAIAAAACAAAAAEAgAAAAAAAAAAAAAEAAQChAACAMgAAAAQAAAAJAAAAAQAAAAAAAAAAAAAAAQABALACAIA9" +
            "AAAADAAAAAoAAAABQAAAAAAAAAAAAAABAAIA3gAAgCAAAAAEAAAACwAAAAEAgAAAAAAAAAAAAAEAAgAuAwCAKQAAAAgAAAAM" +
            "AAAAAQCAAAAAAAAAAAAAAQABAN4AAIBHAAAABAAAAA0AAAAAAAAAAAAAAAAAAAABAAEAoQAAgFoAAAAEAAAADgAAAAAAAAAA" +
            "AAAAAAAAAAEAAQDeAACAZQAAAAQAAAAPAAAAAAAAAAAAAAAAAAAAAQABAN4AAIB4AAAABAAAABAAAAAAAAAAAAAAAAAAAAAB" +
            "AAEA3gAAgIsAAAAEAAAAEQAAAAAAAAAAAAAAAAAAAAEAAQDVAwCAmQAAAP////8SAAAAAIAAAAAAAAAAAAAAAQACATEAAIAx" +
            "AACA/////xMAAAAAwAAAAAAAAAAAAAABAAMA3gAAgBsDAIAEAAAAFAAAAAAAAAAAAAAAAAAAAAIAAwCqAAAAagAAgCkAAAAV" +
            "AAAAAIAAAAAAAAAAAAAAAQAEAKYDAIC4AAAABAAAABYAAAAAAAAAAAAAAAAAAAACAAQA8QIAgL4AAAAQAAAAFwAAAAAAAAAA" +
            "AAAAAAAAAAEABQChAACAwQAAAAQAAAAYAAAAAAAAAAAAAAAAAAAAAQAFAKEAAIDDAAAABAAAABkAAAAAAAAAAAAAAAAAAAAB" +
            "AAUAoQAAgMUAAAAEAAAAGgAAAAAAAAAAAAAAAAAAAAEABQChAACAywAAAAQAAAAbAAAAAAAAAAAAAAAAAAAAAgAEAPECAIDS" +
            "AAAAEAAAABwAAAAAAAAAAAAAAAAAAAABAAUAoQAAgMEAAAAEAAAAHQAAAAAAAAAAAAAAAAAAAAEABQChAACAwwAAAAQAAAAe" +
            "AAAAAAAAAAAAAAAAAAAAAQAFAKEAAIDFAAAABAAAAB8AAAAAAAAAAAAAAAAAAAABAAUAoQAAgMsAAAAEAAAAIAAAAAAAAAAA" +
            "AAAAAAAAAAEABAChAACA1wAAAAQAAAAhAAAAAAAAAAAAAAAAAAAAAQAEAEwAAIDfAAAAAQAAACIAAAAAQAAAAAAAAAAAAAAB" +
            "AAEA8QAAgOcAAAD/////IwAAAAEAAAAAAAAAAAAAAAEAAgExAACAMQAAgP////8kAAAAAQAAAAAAAAAAAAAAAQADAN4AAIAb" +
            "AwCABAAAACUAAAABAAAAAAAAAAAAAAABAAMAHwIAgGoAAIAIAAAAJgAAAAEAAAAAAAAAAAAAAAEABAAfAgCAmwAAgAQAAAAn" +
            "AAAAAQAAAAAAAAAAAAAAAQAFAIsDAICbAACAAgAAACgAAAABAAAAAAAAAAAAAAABAAUAiwMAgAoDAIACAAAAKQAAAAEAAAAA" +
            "AAAAAAAAAAEABAChAACACgMAgAQAAAAqAAAAAQAAAAAAAAAAAAAAAQABAKEAAID3AAAABAAAACsAAAABQAAAAAAAAAAAAAAB" +
            "AAEA1QMAgAQBAAD/////LAAAAAHAAAAAAAAAAAAAAAEAAgExAACAMQAAgP////8tAAAAAUAAAAAAAAAAAAAAAQADAN4AAIAb" +
            "AwCABAAAAC4AAAABAAAAAAAAAAAAAAABAAMAUQAAgGoAAIABAAAALwAAAAEAAAAAAAAAAAAAAAEAAQChAACADwEAAAQAAAAw" +
            "AAAAAQAAAAAAAAAAAAAAAQABAKEAAIAYAQAABAAAADEAAAABAAAAAAAAAAAAAAABAAEApgMAgCIBAAAEAAAAMgAAAAEAAAAA" +
            "AAAAAAAAAAEAAQDVAwCAMQEAAP////8zAAAAAYAAAAAAAAAAAAAAAQACATEAAIAxAACA/////zQAAAABwAAAAAAAAAAAAAAB" +
            "AAMA3gAAgBsDAIAEAAAANQAAAAEAAAAAAAAAAAAAAAEAAwBIAwCAagAAgP////82AAAAAYAAAAAAAAAAAAAAAQAEATEAAIAx" +
            "AACA/////zcAAAABQAAAAAAAAAAAAAABAAUA3gAAgBsDAIAEAAAAOAAAAAEAAAAAAAAAAAAAAAEABQBRAACAagAAgAEAAAA5" +
            "AAAAAQAAAAAAAAAAAAAAAQABANUDAIA9AQAA/////zoAAAABwAAAAAAAAAAAAAABAAIBMQAAgDEAAID/////OwAAAAFAAAAA" +
            "AAAAAAAAAAEAAwDeAACAGwMAgAQAAAA8AAAAAQAAAAAAAAAAAAAAAQADAE0BAABqAACADAAAAD0AAAABAAAAAAAAAAAAAAAB" +
            "AAQA3gAAgCAAAAAEAAAAPgAAAAEAgAAAAAAAAAAAAAEABAAuAwCAKQAAAAgAAAA/AAAAAQCAAAAAAAAAAAAAAQABAN4AAIBY" +
            "AQAABAAAAEAAAAAAAAAAAAAAAAAAAAABAAEATAAAgGwBAAABAAAAQQAAAAEAAAAAAAAAAAAAAAEAAQBMAACAiQEAAAEAAABC" +
            "AAAAAQAAAAAAAAAAAAAAbV9MaW5lU3BhY2luZwBtX0RlZmF1bHRNYXRlcmlhbABtX0ZpbGVJRABtX1BhdGhJRABtX0ZvbnRT" +
            "aXplAG1fVGV4dHVyZQBtX0FzY2lpU3RhcnRPZmZzZXQAbV9UcmFja2luZwBtX0NoYXJhY3RlclNwYWNpbmcAbV9DaGFyYWN0" +
            "ZXJQYWRkaW5nAG1fQ29udmVydENhc2UAbV9DaGFyYWN0ZXJSZWN0cwBDaGFyYWN0ZXJJbmZvAGluZGV4AHV2AHgAeQB3aWR0" +
            "aABoZWlnaHQAdmVydABhZHZhbmNlAGZsaXBwZWQAbV9LZXJuaW5nVmFsdWVzAG1fUGl4ZWxTY2FsZQBtX0ZvbnREYXRhAG1f" +
            "QXNjZW50AG1fRGVzY2VudABtX0RlZmF1bHRTdHlsZQBtX0ZvbnROYW1lcwBtX0ZhbGxiYWNrRm9udHMAUFB0cjxGb250PgBt" +
            "X0ZvbnRSZW5kZXJpbmdNb2RlAG1fVXNlTGVnYWN5Qm91bmRzQ2FsY3VsYXRpb24AbV9TaG91bGRSb3VuZEFkdmFuY2VWYWx1" +
            "ZQAAAAAA";

        private const string TypeTree21_Material_B64 =
            "FQAAAAD//9hxNG2ZC7wpTQL0w2a/G21MAAAAJwEAAAYAAAAAAAAANwAAgP////8AAAAAAIAAAAAAAAAAAAAAAQABAEgDAICr" +
            "AQCA/////wEAAAABgAgAAAAAAAAAAAABAAIBMQAAgDEAAID/////AgAAAAFACAAAAAAAAAAAAAEAAwDeAACAGwMAgAQAAAAD" +
            "AAAAAQAIAAAAAAAAAAAAAQADAFEAAIBqAACAAQAAAAQAAAABAAgAAAAAAAAAAAABAAEACQAAABYAAAAMAAAABQAAAAAAAAAA" +
            "AAAAAAAAAAEAAgDeAACAHwAAAAQAAAAGAAAAAQCAAAAAAAAAAAAAAQACAC4DAIAoAAAACAAAAAcAAAABAIAAAAAAAAAAAAAB" +
            "AAEASAMAgDEAAAD/////CAAAAACAAAAAAAAAAAAAAAEAAgExAACAMQAAgP////8JAAAAAUAAAAAAAAAAAAAAAQADAN4AAIAb" +
            "AwCABAAAAAoAAAABAAAAAAAAAAAAAAABAAMAUQAAgGoAAIABAAAACwAAAAEAAAAAAAAAAAAAAAEAAQCmAwCAQgAAAAQAAAAM" +
            "AAAAAAAAAAAAAAAAAAAAAQABAEwAAIBSAAAAAQAAAA0AAAAAAAAAAAAAAAAAAAABAAEATAAAgG0AAAABAAAADgAAAABAAAAA" +
            "AAAAAAAAAAEAAQDeAACAfQAAAAQAAAAPAAAAAAAAAAAAAAAAAAAAAQABAPEAAICRAAAA/////xAAAAAAgAAAAAAAAAAAAAAB" +
            "AAIBMQAAgDEAAID/////EQAAAACAAAAAAAAAAAAAAAEAAwDeAACAGwMAgAQAAAASAAAAAAAAAAAAAAAAAAAAAQADAB8CAIBq" +
            "AACA/////xMAAAAAgAAAAAAAAAAAAAABAAQASAMAgJsAAID/////FAAAAACAAAAAAAAAAAAAAAEABQExAACAMQAAgP////8V" +
            "AAAAAUAAAAAAAAAAAAAAAQAGAN4AAIAbAwCABAAAABYAAAABAAAAAAAAAAAAAAABAAYAUQAAgGoAAIABAAAAFwAAAAEAAAAA" +
            "AAAAAAAAAAEABABIAwCACgMAgP////8YAAAAAIAAAAAAAAAAAAAAAQAFATEAAIAxAACA/////xkAAAABQAAAAAAAAAAAAAAB" +
            "AAYA3gAAgBsDAIAEAAAAGgAAAAEAAAAAAAAAAAAAAAEABgBRAACAagAAgAEAAAAbAAAAAQAAAAAAAAAAAAAAAQABANUDAICe" +
            "AAAA/////xwAAAAAgAAAAAAAAAAAAAABAAIBMQAAgDEAAID/////HQAAAADAAAAAAAAAAAAAAAEAAwDeAACAGwMAgAQAAAAe" +
            "AAAAAAAAAAAAAAAAAAAAAQADAEgDAIBqAACA/////x8AAAAAgAAAAAAAAAAAAAABAAQBMQAAgDEAAID/////IAAAAAFAAAAA" +
            "AAAAAAAAAAEABQDeAACAGwMAgAQAAAAhAAAAAQAAAAAAAAAAAAAAAQAFAFEAAIBqAACAAQAAACIAAAABAAAAAAAAAAAAAAAD" +
            "AAEAswAAAMYAAAD/////IwAAAACAAAAAAAAAAAAAAAEAAgDxAACA2AAAAP////8kAAAAAIAAAAAAAAAAAAAAAQADATEAAIAx" +
            "AACA/////yUAAAAAgAAAAAAAAAAAAAABAAQA3gAAgBsDAIAEAAAAJgAAAAAAAAAAAAAAAAAAAAEABAAfAgCAagAAgP////8n" +
            "AAAAAIAAAAAAAAAAAAAAAQAFAEgDAICbAACA/////ygAAAAAgAAAAAAAAAAAAAABAAYBMQAAgDEAAID/////KQAAAAFAAAAA" +
            "AAAAAAAAAAEABwDeAACAGwMAgAQAAAAqAAAAAQAAAAAAAAAAAAAAAQAHAFEAAIBqAACAAQAAACsAAAABAAAAAAAAAAAAAAAB" +
            "AAUA4gAAAAoDAIAcAAAALAAAAAAAAAAAAAAAAAAAAAEABgCwAgCA7gAAAAwAAAAtAAAAAAAAAAAAAAAAAAAAAQAHAN4AAIAf" +
            "AAAABAAAAC4AAAABAIAAAAAAAAAAAAABAAcALgMAgCgAAAAIAAAALwAAAAEAgAAAAAAAAAAAAAEABgDcAwCA+AAAAAgAAAAw" +
            "AAAAAAAgAAAAAAAAAAAAAQAHAKEAAIAAAQAABAAAADEAAAAAACAAAAAAAAAAAAABAAcAoQAAgAIBAAAEAAAAMgAAAAAAIAAA" +
            "AAAAAAAAAAEABgDcAwCABAEAAAgAAAAzAAAAAAAgAAAAAAAAAAAAAQAHAKEAAIAAAQAABAAAADQAAAAAACAAAAAAAAAAAAAB" +
            "AAcAoQAAgAIBAAAEAAAANQAAAAAAIAAAAAAAAAAAAAEAAgDxAACADQEAAP////82AAAAAIAAAAAAAAAAAAAAAQADATEAAIAx" +
            "AACA/////zcAAAAAgAAAAAAAAAAAAAABAAQA3gAAgBsDAIAEAAAAOAAAAAAAAAAAAAAAAAAAAAEABAAfAgCAagAAgP////85" +
            "AAAAAIAAAAAAAAAAAAAAAQAFAEgDAICbAACA/////zoAAAAAgAAAAAAAAAAAAAABAAYBMQAAgDEAAID/////OwAAAAFAAAAA" +
            "AAAAAAAAAAEABwDeAACAGwMAgAQAAAA8AAAAAQAAAAAAAAAAAAAAAQAHAFEAAIBqAACAAQAAAD0AAAABAAAAAAAAAAAAAAAB" +
            "AAUAoQAAgAoDAIAEAAAAPgAAAAAAAAAAAAAAAAAAAAEAAgDxAACAFgEAAP////8/AAAAAIAAAAAAAAAAAAAAAQADATEAAIAx" +
            "AACA/////0AAAAAAgAAAAAAAAAAAAAABAAQA3gAAgBsDAIAEAAAAQQAAAAAAAAAAAAAAAAAAAAEABAAfAgCAagAAgP////9C" +
            "AAAAAIAAAAAAAAAAAAAAAQAFAEgDAICbAACA/////0MAAAAAgAAAAAAAAAAAAAABAAYBMQAAgDEAAID/////RAAAAAFAAAAA" +
            "AAAAAAAAAAEABwDeAACAGwMAgAQAAABFAAAAAQAAAAAAAAAAAAAAAQAHAFEAAIBqAACAAQAAAEYAAAABAAAAAAAAAAAAAAAB" +
            "AAUAVgAAgAoDAIAQAAAARwAAAAAAIAAAAAAAAAAAAAEABgChAACAHwEAAAQAAABIAAAAAQAgAAAAAAAAAAAAAQAGAKEAAIAh" +
            "AQAABAAAAEkAAAABACAAAAAAAAAAAAABAAYAoQAAgCMBAAAEAAAASgAAAAEAIAAAAAAAAAAAAAEABgChAACAJQEAAAQAAABL" +
            "AAAAAQAgAAAAAAAAAAAATWF0ZXJpYWwAUFB0cjxTaGFkZXI+AG1fU2hhZGVyAG1fRmlsZUlEAG1fUGF0aElEAG1fU2hhZGVy" +
            "S2V5d29yZHMAbV9MaWdodG1hcEZsYWdzAG1fRW5hYmxlSW5zdGFuY2luZ1ZhcmlhbnRzAG1fRG91YmxlU2lkZWRHSQBtX0N1" +
            "c3RvbVJlbmRlclF1ZXVlAHN0cmluZ1RhZ01hcABkaXNhYmxlZFNoYWRlclBhc3NlcwBVbml0eVByb3BlcnR5U2hlZXQAbV9T" +
            "YXZlZFByb3BlcnRpZXMAbV9UZXhFbnZzAFVuaXR5VGV4RW52AG1fVGV4dHVyZQBtX1NjYWxlAHgAeQBtX09mZnNldABtX0Zs" +
            "b2F0cwBtX0NvbG9ycwByAGcAYgBhAAAAAAA=";

        private const string TypeTree28_Texture2D_B64 =
            "HAAAAAD//1EtxhVsLWIcnwO022SQ9WkmAAAAnQEAAAIAAABqAwCANwAAgP////8AAAAAAIAAAAAAAAAAAAAAAQABAEgDAICr" +
            "AQCA/////wEAAAABgAgAAAAAAAAAAAABAAIBMQAAgDEAAID/////AgAAAAFACAAAAAAAAAAAAAEAAwDeAACAGwMAgAQAAAAD" +
            "AAAAAQAIAAAAAAAAAAAAAQADAFEAAIBqAACAAQAAAAQAAAABAAgAAAAAAAAAAAABAAEA3gAAgAAAAAAEAAAABQAAAAAAAAAA" +
            "AAAAAAAAAAEAAQBMAACAFwAAAAEAAAAGAAAAAEAAAAAAAAAAAAAAAQABAN4AAIArAAAABAAAAAcAAAAQAAAAAAAAAAAAAAAB" +
            "AAEA3gAAgDMAAAAEAAAACAAAABAAAAAAAAAAAAAAAAEAAQDeAACAPAAAAAQAAAAJAAAAEAAAAAAAAAAAAAAAAQABAN4AAIBQ" +
            "AAAABAAAAAoAAAABAAAAAAAAAAAAAAABAAEA3gAAgGAAAAAEAAAACwAAABAAAAAAAAAAAAAAAAEAAQBMAACAawAAAAEAAAAM" +
            "AAAAAAAAAAAAAAAAAAAAAQABAEwAAIB4AAAAAQAAAA0AAAAAAAAAAAAAAAAAAAABAAEATAAAgJMAAAABAAAADgAAAAEAAAAA" +
            "AAAAAAAAAAEAAQBMAACApAAAAAEAAAAPAAAAAEAAAAAAAAAAAAAAAQABAN4AAIC3AAAABAAAABAAAAAAQAAAAAAAAAAAAAAB" +
            "AAEA3gAAgNIAAAAEAAAAEQAAABAAAAAAAAAAAAAAAAEAAQDeAACA3wAAAAQAAAASAAAAAQAAAAAAAAAAAAAAAgABAPIAAAAE" +
            "AQAAGAAAABMAAAAAAAAAAAAAAAAAAAABAAIA3gAAgBYBAAAEAAAAFAAAAAAAAAAAAAAAAAAAAAEAAgDeAACAIwEAAAQAAAAV" +
            "AAAAAAAAAAAAAAAAAAAAAQACAKEAAIArAQAABAAAABYAAAAAAAAAAAAAAAAAAAABAAIA3gAAgDUBAAAEAAAAFwAAAAAAAAAA" +
            "AAAAAAAAAAEAAgDeAACAPQEAAAQAAAAYAAAAAAAAAAAAAAAAAAAAAQACAN4AAIBFAQAABAAAABkAAAAAAAAAAAAAAAAAAAAB" +
            "AAEA3gAAgE0BAAAEAAAAGgAAAAAAAAAAAAAAAAAAAAEAAQDeAACAXgEAAAQAAAAbAAAAAAAAAAAAAAAAAAAAAQABAX4DAIBr" +
            "AQAA/////xwAAAABQAAAAAAAAAAAAAABAAIA3gAAgBsDAIAEAAAAHQAAAAEAAAAAAAAAAAAAAAEAAgCgAwCAagAAgAEAAAAe" +
            "AAAAAQAAAAAAAAAAAAAAAQABAHYBAACEAQAA/////x8AAAAAgAAAAAAAAAAAAAABAAIApgMAgJEBAAAEAAAAIAAAAAAAAAAA" +
            "AAAAAAAAAAEAAgCmAwCAGwMAgAQAAAAhAAAAAAAAAAAAAAAAAAAAAQACAEgDAICYAQAA/////yIAAAAAgAAAAAAAAAAAAAAB" +
            "AAMBMQAAgDEAAID/////IwAAAAFAAAAAAAAAAAAAAAEABADeAACAGwMAgAQAAAAkAAAAAQAAAAAAAAAAAAAAAQAEAFEAAIBq" +
            "AACAAQAAACUAAAABAAAAAAAAAAAAAABtX0ZvcmNlZEZhbGxiYWNrRm9ybWF0AG1fRG93bnNjYWxlRmFsbGJhY2sAbV9XaWR0" +
            "aABtX0hlaWdodABtX0NvbXBsZXRlSW1hZ2VTaXplAG1fVGV4dHVyZUZvcm1hdABtX01pcENvdW50AG1fSXNSZWFkYWJsZQBt" +
            "X0lnbm9yZU1hc3RlclRleHR1cmVMaW1pdABtX0lzUHJlUHJvY2Vzc2VkAG1fU3RyZWFtaW5nTWlwbWFwcwBtX1N0cmVhbWlu" +
            "Z01pcG1hcHNQcmlvcml0eQBtX0ltYWdlQ291bnQAbV9UZXh0dXJlRGltZW5zaW9uAEdMVGV4dHVyZVNldHRpbmdzAG1fVGV4" +
            "dHVyZVNldHRpbmdzAG1fRmlsdGVyTW9kZQBtX0FuaXNvAG1fTWlwQmlhcwBtX1dyYXBVAG1fV3JhcFYAbV9XcmFwVwBtX0xp" +
            "Z2h0bWFwRm9ybWF0AG1fQ29sb3JTcGFjZQBpbWFnZSBkYXRhAFN0cmVhbWluZ0luZm8AbV9TdHJlYW1EYXRhAG9mZnNldABw" +
            "YXRoAAAAAAA=";

        private static readonly byte[] s_MatTemplate = Convert.FromBase64String(MaterialTemplate136B_B64);
        private static readonly byte[] s_TexTemplate = Convert.FromBase64String(TextureTemplate108B_B64);
        private static readonly byte[] s_Tt142 = Convert.FromBase64String(TypeTree142_AssetBundle_B64);
        private static readonly byte[] s_Tt128 = Convert.FromBase64String(TypeTree128_Font_B64);
        private static readonly byte[] s_Tt21 = Convert.FromBase64String(TypeTree21_Material_B64);
        private static readonly byte[] s_Tt28 = Convert.FromBase64String(TypeTree28_Texture2D_B64);

        private static readonly Dictionary<string, Font> s_MemoryFontCache =
            new Dictionary<string, Font>(StringComparer.OrdinalIgnoreCase);
        private static readonly List<UnityEngine.Object> s_PinnedAssets = new List<UnityEngine.Object>();
        private static int s_CabCounter = 1;

        /// <summary>
        /// Loads a loose .ttf or .otf file as a real Unity 2019.4.41f1 dynamic Font by wrapping it
        /// inside an in-memory UnityFS v7 + SerializedFile v21 AssetBundle and calling AssetBundle.LoadFromMemory().
        /// Results are cached by (fullPath, fileLength, lastWriteUtcTicks) and pinned permanently.
        /// </summary>
        public static Font LoadDynamicFontFromFile(string ttfPath, string fontAssetName, float defaultFontSize)
        {
            if (string.IsNullOrEmpty(ttfPath) || !File.Exists(ttfPath))
            {
                return null;
            }

            try
            {
                string absPath = Path.GetFullPath(ttfPath);
                FileInfo fi = new FileInfo(absPath);
                string cacheKey = absPath + "|" + fi.Length.ToString() + "|" + fi.LastWriteTimeUtc.Ticks.ToString();

                Font cached;
                if (s_MemoryFontCache.TryGetValue(cacheKey, out cached) && cached != null)
                {
                    return cached;
                }

                byte[] ttfBytes = File.ReadAllBytes(absPath);
                if (ttfBytes == null || ttfBytes.Length < 64)
                {
                    ModLogger.Warn("UnityFontBundleBuilder: file too small to be a valid TTF/OTF: " + absPath);
                    return null;
                }

                string safeAssetName = string.IsNullOrEmpty(fontAssetName)
                    ? Path.GetFileNameWithoutExtension(absPath)
                    : fontAssetName;
                string familyName = Path.GetFileNameWithoutExtension(absPath);
                string slug = SanitizeSlug(safeAssetName);
                int serial = s_CabCounter++;
                string cabName = BuildUniqueCabName(cacheKey, serial);
                string bundleName = "poeviethoa_custom_" + slug + "_" + serial.ToString();
                string containerKey = "assets/poeviethoa/custom/" + slug + ".ttf";

                byte[] bundleBytes = BuildSingleFontBundleBytes(
                    safeAssetName,
                    familyName,
                    containerKey,
                    bundleName,
                    cabName,
                    ttfBytes,
                    defaultFontSize
                );

                AssetBundle bundle = AssetBundle.LoadFromMemory(bundleBytes);
                if (bundle == null)
                {
                    ModLogger.Warn("UnityFontBundleBuilder: AssetBundle.LoadFromMemory returned null for " + absPath);
                    return null;
                }

                PinForever(bundle);

                Font loaded = bundle.LoadAsset<Font>(containerKey);
                if (loaded == null)
                {
                    Font[] all = bundle.LoadAllAssets<Font>();
                    if (all != null && all.Length > 0)
                    {
                        loaded = all[0];
                    }
                }

                if (loaded == null)
                {
                    ModLogger.Warn("UnityFontBundleBuilder: LoadAsset<Font> returned null for " + absPath);
                    return null;
                }

                PinFontForever(loaded);
                s_MemoryFontCache[cacheKey] = loaded;
                return loaded;
            }
            catch (Exception ex)
            {
                ModLogger.Error("UnityFontBundleBuilder.LoadDynamicFontFromFile failed for '" + ttfPath + "': " + ex);
                return null;
            }
        }

        /// <summary>
        /// Pins an AssetBundle or Font/Material/Texture permanently in RAM so scene transitions
        /// and Resources.UnloadUnusedAssets() can never collect it. Never calls AssetBundle.Unload().
        /// </summary>
        public static void PinForever(UnityEngine.Object obj)
        {
            if (obj == null)
            {
                return;
            }
            try
            {
                obj.hideFlags |= HideFlags.DontUnloadUnusedAsset;
                UnityEngine.Object.DontDestroyOnLoad(obj);
            }
            catch
            {
            }
            s_PinnedAssets.Add(obj);
        }

        public static void PinFontForever(Font font)
        {
            if (font == null)
            {
                return;
            }
            PinForever(font);
            if (font.material != null)
            {
                PinForever(font.material);
                if (font.material.mainTexture != null)
                {
                    PinForever(font.material.mainTexture);
                }
            }
        }

        /// <summary>
        /// Builds a complete, spec-exact Unity 2019.4.41f1 UnityFS v7 + SerializedFile v21 AssetBundle
        /// containing 4 objects: AssetBundle (1), Font (101), Material (201), Texture2D (301).
        /// Exposed publicly so standalone verification tools can audit its exact binary structure.
        /// </summary>
        public static byte[] BuildSingleFontBundleBytes(
            string fontAssetName,
            string fontFamilyName,
            string containerKey,
            string bundleName,
            string cabName,
            byte[] ttfBytes,
            float fontSize)
        {
            if (ttfBytes == null || ttfBytes.Length == 0)
            {
                throw new ArgumentException("ttfBytes is empty");
            }
            if (fontSize <= 1f)
            {
                fontSize = 20f;
            }

            float ascent;
            float descent;
            float lineSpacing;
            ComputeSfntMetrics(ttfBytes, fontSize, out ascent, out descent, out lineSpacing);

            const long pidBundle = 1L;
            const long pidFont = 101L;
            const long pidMat = 201L;
            const long pidTex = 301L;

            byte[] objBundle = BuildAssetBundleObject(bundleName, containerKey, pidFont, pidMat, pidTex);
            byte[] objFont = BuildFontObject(
                fontAssetName,
                fontFamilyName,
                ttfBytes,
                fontSize,
                ascent,
                descent,
                lineSpacing,
                pidMat,
                pidTex
            );
            byte[] objMat = BuildMaterialObject(pidTex);
            byte[] objTex = (byte[])s_TexTemplate.Clone();

            byte[] sfBytes = BuildSerializedFile(
                new long[] { pidBundle, pidFont, pidMat, pidTex },
                new int[] { 0, 1, 2, 3 },
                new byte[][] { objBundle, objFont, objMat, objTex }
            );

            return WrapInUnityFSv7(cabName, sfBytes);
        }

        private static byte[] BuildAssetBundleObject(
            string bundleName,
            string containerKey,
            long pidFont,
            long pidMat,
            long pidTex)
        {
            using (MemoryStream ms = new MemoryStream())
            using (BinaryWriter w = new BinaryWriter(ms, Encoding.UTF8))
            {
                string normKey = (containerKey ?? "assets/poeviethoa/custom/font.ttf").ToLowerInvariant();
                string normBundle = string.IsNullOrEmpty(bundleName) ? "poeviethoa_custom" : bundleName;

                // m_Name
                WriteAlignedString(w, normBundle);

                // m_PreloadTable: Shader(1, 10101), Texture(0, pidTex), Material(0, pidMat), Font(0, pidFont)
                w.Write(4);
                WritePPtr(w, 1, GuiTextShaderPathId);
                WritePPtr(w, 0, pidTex);
                WritePPtr(w, 0, pidMat);
                WritePPtr(w, 0, pidFont);

                // m_Container: 3 AssetInfo entries for the font triplet (Font, Material, Texture)
                w.Write(3);
                WriteContainerEntry(w, normKey, 0, 4, 0, pidFont);
                WriteContainerEntry(w, normKey, 0, 4, 0, pidMat);
                WriteContainerEntry(w, normKey, 0, 4, 0, pidTex);

                // m_MainAsset (empty)
                w.Write(0); // preloadIndex
                w.Write(0); // preloadSize
                WritePPtr(w, 0, 0L);

                // m_RuntimeCompatibility
                w.Write(1u);
                // m_AssetBundleName
                WriteAlignedString(w, normBundle);
                // m_Dependencies (empty)
                w.Write(0);
                // m_IsStreamedSceneAssetBundle (bool + align4)
                w.Write((byte)0);
                Align4(w);
                // m_ExplicitDataLayout
                w.Write(0);
                // m_PathFlags
                w.Write(0);
                // m_SceneHashes (empty)
                w.Write(0);

                return ms.ToArray();
            }
        }

        private static void WriteContainerEntry(
            BinaryWriter w, string key, int preloadIndex, int preloadSize, int fileId, long pathId)
        {
            WriteAlignedString(w, key);
            w.Write(preloadIndex);
            w.Write(preloadSize);
            WritePPtr(w, fileId, pathId);
        }

        private static byte[] BuildFontObject(
            string fontAssetName,
            string fontFamilyName,
            byte[] ttfBytes,
            float fontSize,
            float ascent,
            float descent,
            float lineSpacing,
            long pidMat,
            long pidTex)
        {
            using (MemoryStream ms = new MemoryStream(ttfBytes.Length + 256))
            using (BinaryWriter w = new BinaryWriter(ms, Encoding.UTF8))
            {
                // m_Name
                WriteAlignedString(w, string.IsNullOrEmpty(fontAssetName) ? "PoEVH_CustomFont" : fontAssetName);
                // m_LineSpacing
                w.Write(lineSpacing);
                // m_DefaultMaterial
                WritePPtr(w, 0, pidMat);
                // m_FontSize
                w.Write(fontSize);
                // m_Texture
                WritePPtr(w, 0, pidTex);
                // m_AsciiStartOffset
                w.Write(0);
                // m_Tracking
                w.Write(1.0f);
                // m_CharacterSpacing
                w.Write(0);
                // m_CharacterPadding
                w.Write(1);
                // m_ConvertCase = -2 (kDynamicFont!)
                w.Write(-2);
                // m_CharacterRects (empty)
                w.Write(0);
                // m_KerningValues (empty)
                w.Write(0);
                // m_PixelScale
                w.Write(0.1f);
                // m_FontData (int32 length + bytes + align4)
                w.Write(ttfBytes.Length);
                w.Write(ttfBytes);
                Align4(w);
                // m_Ascent, m_Descent, m_DefaultStyle (0 = Normal)
                w.Write(ascent);
                w.Write(descent);
                w.Write(0u);
                // m_FontNames (1 entry)
                w.Write(1);
                WriteAlignedString(w, string.IsNullOrEmpty(fontFamilyName) ? "CustomFont" : fontFamilyName);
                // m_FallbackFonts (empty)
                w.Write(0);
                // m_FontRenderingMode (0 = Smooth)
                w.Write(0);
                // m_UseLegacyBoundsCalculation (false), m_ShouldRoundAdvanceValue (true)
                w.Write((byte)0);
                w.Write((byte)1);

                return ms.ToArray();
            }
        }

        private static byte[] BuildMaterialObject(long pidTex)
        {
            byte[] mat = (byte[])s_MatTemplate.Clone();
            // Patch m_Shader = PPtr(fileID=1, pathID=10101)
            WriteInt32LE(mat, MaterialShaderPPtrOffset, 1);
            WriteInt64LE(mat, MaterialShaderPPtrOffset + 4, GuiTextShaderPathId);
            // Patch _MainTex = PPtr(fileID=0, pathID=pidTex)
            WriteInt32LE(mat, MaterialMainTexPPtrOffset, 0);
            WriteInt64LE(mat, MaterialMainTexPPtrOffset + 4, pidTex);
            return mat;
        }

        private static byte[] BuildSerializedFile(long[] pathIds, int[] typeIndices, byte[][] objectBlobs)
        {
            // Assemble 8-byte aligned object data stream first to know exact byte offsets
            uint[] objOffsets = new uint[objectBlobs.Length];
            byte[] dataStream;
            using (MemoryStream dataMs = new MemoryStream())
            {
                for (int i = 0; i < objectBlobs.Length; i++)
                {
                    long cur = dataMs.Position;
                    long aligned = (cur + 7L) & ~7L;
                    while (dataMs.Position < aligned)
                    {
                        dataMs.WriteByte(0);
                    }
                    objOffsets[i] = (uint)dataMs.Position;
                    dataMs.Write(objectBlobs[i], 0, objectBlobs[i].Length);
                }
                dataStream = dataMs.ToArray();
            }

            // Build SerializedFile v21 metadata (little-endian)
            byte[] metaBytes;
            using (MemoryStream metaMs = new MemoryStream(10240))
            using (BinaryWriter w = new BinaryWriter(metaMs, Encoding.UTF8))
            {
                // m_UnityVersion (cstr)
                WriteCString(w, UnityVersion);
                // m_TargetPlatform (Win64 = 19)
                w.Write(TargetPlatformWin64);
                // m_EnableTypeTree = 1
                w.Write((byte)1);

                // m_Types (4 types matching typeIndices 0..3: 142, 128, 21, 28)
                w.Write(4);
                w.Write(s_Tt142);
                w.Write(s_Tt128);
                w.Write(s_Tt21);
                w.Write(s_Tt28);

                // m_Objects
                w.Write(objectBlobs.Length);
                Align4(w);
                for (int i = 0; i < objectBlobs.Length; i++)
                {
                    w.Write(pathIds[i]);
                    w.Write(objOffsets[i]);
                    w.Write((uint)objectBlobs[i].Length);
                    w.Write(typeIndices[i]);
                }

                // m_ScriptTypes (0)
                w.Write(0);

                // m_Externals (1: library/unity default resources)
                w.Write(1);
                WriteCString(w, string.Empty); // tempEmpty
                w.Write(s_DefaultResourcesGuid);
                w.Write(0); // type
                WriteCString(w, DefaultResourcesPath);

                // m_RefTypes (0) + m_UserInformation ("") = 5 zero bytes (ver >= 20)
                w.Write(0);
                w.Write((byte)0);

                metaBytes = metaMs.ToArray();
            }

            uint headerAndMetaEnd = 20u + (uint)metaBytes.Length;
            uint dataOffset = Math.Max(4096u, (headerAndMetaEnd + 15u) & ~15u);
            uint fileSize = dataOffset + (uint)dataStream.Length;

            byte[] sf = new byte[fileSize];
            // 20-byte Big-Endian SerializedFile header
            WriteUInt32BE(sf, 0, (uint)metaBytes.Length);
            WriteUInt32BE(sf, 4, fileSize);
            WriteUInt32BE(sf, 8, SerializedFileVersion);
            WriteUInt32BE(sf, 12, dataOffset);
            sf[16] = 0; // endianness = little-endian
            sf[17] = 0;
            sf[18] = 0;
            sf[19] = 0;

            Buffer.BlockCopy(metaBytes, 0, sf, 20, metaBytes.Length);
            Buffer.BlockCopy(dataStream, 0, sf, (int)dataOffset, dataStream.Length);
            return sf;
        }

        private static byte[] WrapInUnityFSv7(string cabName, byte[] sfBytes)
        {
            byte[] blocksInfo;
            using (MemoryStream bi = new MemoryStream(128))
            {
                // 16-byte uncompressedDataHash (zeros valid for uncompressed bundle)
                for (int i = 0; i < 16; i++) bi.WriteByte(0);
                // blockCount = 1 (i32 BE)
                WriteInt32BE(bi, 1);
                // block[0]: uncompressedSize, compressedSize, flags=0x0040 (uncompressed streamed)
                WriteUInt32BE(bi, (uint)sfBytes.Length);
                WriteUInt32BE(bi, (uint)sfBytes.Length);
                WriteUInt16BE(bi, 0x0040);
                // nodeCount = 1 (i32 BE)
                WriteInt32BE(bi, 1);
                // node[0]: offset=0 (u64 BE), size=sfBytes.Length (u64 BE), flags=4 (serialized file, u32 BE), path=cabName\0
                WriteUInt64BE(bi, 0UL);
                WriteUInt64BE(bi, (ulong)sfBytes.Length);
                WriteUInt32BE(bi, 4u);
                byte[] cabUtf8 = Encoding.UTF8.GetBytes(cabName);
                bi.Write(cabUtf8, 0, cabUtf8.Length);
                bi.WriteByte(0);
                blocksInfo = bi.ToArray();
            }

            // Compute header length before 16-byte alignment (UnityFS v7 aligns blocksInfo to 16B)
            byte[] sigBytes = Encoding.ASCII.GetBytes("UnityFS\0");
            byte[] vpBytes = Encoding.ASCII.GetBytes(UnityPlayerVersion + "\0");
            byte[] veBytes = Encoding.ASCII.GetBytes(UnityVersion + "\0");
            int rawHdrLen = sigBytes.Length + 4 + vpBytes.Length + veBytes.Length + 8 + 4 + 4 + 4;
            int alignedHdrLen = (rawHdrLen + 15) & ~15;

            ulong totalBundleSize = (ulong)(alignedHdrLen + blocksInfo.Length + sfBytes.Length);
            byte[] outBuf = new byte[(int)totalBundleSize];

            int pos = 0;
            Buffer.BlockCopy(sigBytes, 0, outBuf, pos, sigBytes.Length); pos += sigBytes.Length;
            WriteUInt32BE(outBuf, pos, UnityFSVersion); pos += 4;
            Buffer.BlockCopy(vpBytes, 0, outBuf, pos, vpBytes.Length); pos += vpBytes.Length;
            Buffer.BlockCopy(veBytes, 0, outBuf, pos, veBytes.Length); pos += veBytes.Length;
            WriteUInt64BE(outBuf, pos, totalBundleSize); pos += 8;
            WriteUInt32BE(outBuf, pos, (uint)blocksInfo.Length); pos += 4;
            WriteUInt32BE(outBuf, pos, (uint)blocksInfo.Length); pos += 4;
            WriteUInt32BE(outBuf, pos, 0x40u); pos += 4; // uncompressed blocksInfo at start

            // Padding bytes from pos..alignedHdrLen are already 0
            pos = alignedHdrLen;
            Buffer.BlockCopy(blocksInfo, 0, outBuf, pos, blocksInfo.Length);
            pos += blocksInfo.Length;
            Buffer.BlockCopy(sfBytes, 0, outBuf, pos, sfBytes.Length);
            return outBuf;
        }

        /// <summary>
        /// Reads unitsPerEm (head) and ascender/descender/lineGap (hhea) from raw TrueType/OpenType bytes
        /// so Unity's dynamic Font reports accurate lineHeight and ascent for custom fonts.
        /// </summary>
        private static void ComputeSfntMetrics(
            byte[] data, float fontSize, out float ascent, out float descent, out float lineSpacing)
        {
            ascent = fontSize * 0.80f;
            descent = -fontSize * 0.25f;
            lineSpacing = fontSize * 1.20f;

            try
            {
                if (data == null || data.Length < 12)
                {
                    return;
                }
                ushort numTables = ReadUInt16BE(data, 4);
                int headOff = -1;
                int hheaOff = -1;
                for (int i = 0; i < numTables; i++)
                {
                    int rec = 12 + i * 16;
                    if (rec + 16 > data.Length)
                    {
                        break;
                    }
                    uint tag = ReadUInt32BE(data, rec);
                    int off = (int)ReadUInt32BE(data, rec + 8);
                    if (tag == 0x68656164u) // 'head'
                    {
                        headOff = off;
                    }
                    else if (tag == 0x68686561u) // 'hhea'
                    {
                        hheaOff = off;
                    }
                }

                if (headOff >= 0 && hheaOff >= 0 && headOff + 20 <= data.Length && hheaOff + 10 <= data.Length)
                {
                    ushort unitsPerEm = ReadUInt16BE(data, headOff + 18);
                    short asc = ReadInt16BE(data, hheaOff + 4);
                    short desc = ReadInt16BE(data, hheaOff + 6);
                    short gap = ReadInt16BE(data, hheaOff + 8);

                    if (unitsPerEm > 0 && asc > 0)
                    {
                        float scale = fontSize / (float)unitsPerEm;
                        ascent = asc * scale;
                        descent = desc * scale;
                        lineSpacing = (asc - desc + gap) * scale;
                        if (lineSpacing < fontSize * 0.8f)
                        {
                            lineSpacing = ascent - descent;
                        }
                    }
                }
            }
            catch
            {
            }
        }

        private static string BuildUniqueCabName(string seed, int serial)
        {
            // Deterministic 64-bit FNV-1a hash x2 + monotonic serial -> 32 lowercase hex chars after "CAB-"
            ulong h1 = 14695981039346656037UL;
            ulong h2 = 1099511628211UL ^ (ulong)(uint)serial;
            if (!string.IsNullOrEmpty(seed))
            {
                for (int i = 0; i < seed.Length; i++)
                {
                    char c = seed[i];
                    h1 ^= (ulong)c;
                    h1 *= 1099511628211UL;
                    h2 ^= (ulong)(c * 31 + i);
                    h2 *= 1099511628211UL;
                }
            }
            ulong hi = (h1 & 0xFFFFFFFF00000000UL) | (uint)serial;
            return string.Format("CAB-{0:x16}{1:x16}", hi, h2);
        }

        private static string SanitizeSlug(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return "font";
            }
            StringBuilder sb = new StringBuilder(input.Length);
            for (int i = 0; i < input.Length; i++)
            {
                char c = char.ToLowerInvariant(input[i]);
                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_')
                {
                    sb.Append(c);
                }
                else
                {
                    sb.Append('_');
                }
            }
            return sb.Length > 0 ? sb.ToString() : "font";
        }

        private static void WritePPtr(BinaryWriter w, int fileId, long pathId)
        {
            w.Write(fileId);
            w.Write(pathId);
        }

        private static void WriteAlignedString(BinaryWriter w, string s)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(s ?? string.Empty);
            w.Write(bytes.Length);
            w.Write(bytes);
            Align4(w);
        }

        private static void WriteCString(BinaryWriter w, string s)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(s ?? string.Empty);
            w.Write(bytes);
            w.Write((byte)0);
        }

        private static void Align4(BinaryWriter w)
        {
            long rem = w.BaseStream.Position & 3L;
            if (rem != 0L)
            {
                int pad = (int)(4L - rem);
                for (int i = 0; i < pad; i++)
                {
                    w.Write((byte)0);
                }
            }
        }

        private static void WriteInt32LE(byte[] buf, int off, int val)
        {
            buf[off] = (byte)(val & 0xFF);
            buf[off + 1] = (byte)((val >> 8) & 0xFF);
            buf[off + 2] = (byte)((val >> 16) & 0xFF);
            buf[off + 3] = (byte)((val >> 24) & 0xFF);
        }

        private static void WriteInt64LE(byte[] buf, int off, long val)
        {
            ulong u = (ulong)val;
            for (int i = 0; i < 8; i++)
            {
                buf[off + i] = (byte)((u >> (i * 8)) & 0xFFUL);
            }
        }

        private static void WriteUInt32BE(byte[] buf, int off, uint val)
        {
            buf[off] = (byte)((val >> 24) & 0xFFu);
            buf[off + 1] = (byte)((val >> 16) & 0xFFu);
            buf[off + 2] = (byte)((val >> 8) & 0xFFu);
            buf[off + 3] = (byte)(val & 0xFFu);
        }

        private static void WriteUInt64BE(byte[] buf, int off, ulong val)
        {
            for (int i = 0; i < 8; i++)
            {
                buf[off + i] = (byte)((val >> ((7 - i) * 8)) & 0xFFUL);
            }
        }

        private static void WriteInt32BE(Stream s, int val)
        {
            WriteUInt32BE(s, (uint)val);
        }

        private static void WriteUInt32BE(Stream s, uint val)
        {
            s.WriteByte((byte)((val >> 24) & 0xFFu));
            s.WriteByte((byte)((val >> 16) & 0xFFu));
            s.WriteByte((byte)((val >> 8) & 0xFFu));
            s.WriteByte((byte)(val & 0xFFu));
        }

        private static void WriteUInt16BE(Stream s, ushort val)
        {
            s.WriteByte((byte)((val >> 8) & 0xFFu));
            s.WriteByte((byte)(val & 0xFFu));
        }

        private static void WriteUInt64BE(Stream s, ulong val)
        {
            for (int i = 7; i >= 0; i--)
            {
                s.WriteByte((byte)((val >> (i * 8)) & 0xFFUL));
            }
        }

        private static ushort ReadUInt16BE(byte[] b, int off)
        {
            return (ushort)((b[off] << 8) | b[off + 1]);
        }

        private static short ReadInt16BE(byte[] b, int off)
        {
            return (short)((b[off] << 8) | b[off + 1]);
        }

        private static uint ReadUInt32BE(byte[] b, int off)
        {
            return ((uint)b[off] << 24) | ((uint)b[off + 1] << 16) | ((uint)b[off + 2] << 8) | (uint)b[off + 3];
        }
    }
}
