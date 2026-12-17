using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace ja_learner
{
    public class ClipboardMonitor : NativeWindow, IDisposable
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool AddClipboardFormatListener(IntPtr hwnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

        private const int WM_CLIPBOARDUPDATE = 0x031D;

        private static readonly IntPtr HWND_MESSAGE = new IntPtr(-3);

        private bool _isListening;
        private bool _disposed;

        /// <summary>
        /// 剪贴板变化事件
        /// </summary>
        public event EventHandler ClipboardChanged;

        /// <summary>
        /// 是否正在监听
        /// </summary>
        public bool IsListening => _isListening;

        /// <summary>
        /// 开始监听
        /// </summary>
        public void Start()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(ClipboardMonitor));

            if (_isListening)
                return;

            // 创建仅用于接收消息的隐藏窗口
            if (Handle == IntPtr.Zero)
            {
                CreateHandle(new CreateParams
                {
                    Parent = HWND_MESSAGE
                });
            }

            if (!AddClipboardFormatListener(Handle))
            {
                int error = Marshal.GetLastWin32Error();
                DestroyHandle();
                throw new Win32Exception(error);
            }

            _isListening = true;
        }

        /// <summary>
        /// 停止监听
        /// </summary>
        public void Stop()
        {
            if (!_isListening)
                return;

            if (!RemoveClipboardFormatListener(Handle))
                throw new Win32Exception(Marshal.GetLastWin32Error());

            _isListening = false;
        }

        /// <summary>
        /// 接收 Windows 消息
        /// </summary>
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_CLIPBOARDUPDATE && _isListening)
            {
                ClipboardChanged?.Invoke(this, EventArgs.Empty);

                m.Result = IntPtr.Zero;
                return;
            }

            base.WndProc(ref m);
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            try
            {
                Stop();
            }
            finally
            {
                _isListening = false;
                ClipboardChanged = null;

                if (Handle != IntPtr.Zero)
                    DestroyHandle();
            }
        }
    }
}
