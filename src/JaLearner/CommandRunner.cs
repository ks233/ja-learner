using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace ja_learner
{
    internal class CommandRunner
    {
        public static Process? RunBatch(string fileName, string word, string explain, string sentence)
        {
            string extensions = Path.Combine(
                AppContext.BaseDirectory, "extensions");

            // 只允许 extensions 目录下的批处理文件
            if (string.IsNullOrWhiteSpace(fileName) ||
                Path.GetFileName(fileName) != fileName ||
                fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                throw new ArgumentException("无效的扩展文件名");
            }

            string ext = Path.GetExtension(fileName);

            if (!ext.Equals(".bat", StringComparison.OrdinalIgnoreCase) &&
                !ext.Equals(".cmd", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("必须是 bat 或 cmd 文件");
            }

            string script = Path.Combine(extensions, fileName);

            if (!File.Exists(script))
                throw new FileNotFoundException("找不到扩展", script);

            var psi = new ProcessStartInfo
            {
                FileName = Path.Combine(
                    Environment.SystemDirectory, "cmd.exe"),

                Arguments = "/d /v:off /s /c \"\"%JA_SCRIPT%\"\"",

                WorkingDirectory = extensions,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            // 临时 PATH
            psi.Environment["PATH"] =
                extensions + Path.PathSeparator + psi.Environment["PATH"];

            // 扩展相关环境变量
            psi.Environment["JA_EXTENSIONS"] = extensions;
            psi.Environment["JA_SCRIPT"] = script;

            // 学习数据
            psi.Environment["JA_WORD"] = word;
            psi.Environment["JA_EXPLAIN"] = explain;
            psi.Environment["JA_SENTENCE"] = sentence;

            return Process.Start(psi);
        }
    }
}