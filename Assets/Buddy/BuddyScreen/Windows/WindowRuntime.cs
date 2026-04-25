/* Should manage window rendering and cascading styles
 * Yeah...
 *
 *
 */

using System;
using System.Collections;
using UnityEngine;
using static Buddy.External.User32;
using static Buddy.External.Dwmapi;
using static Buddy.Windows.Global;

namespace Buddy.Windows
{
    public class WindowRuntime : MonoBehaviour
    {
#if !UNITY_EDITOR

        public static bool IsOnPixel = true;
        public static float OpaqueThreshold = 0.5f;

        private IntPtr _hWnd;
        private Camera _camera;
        private Texture2D _pixelTex;

        private bool _isClickThrough;

        private void Awake()
        {
            _hWnd = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;

            SetWindowPos(_hWnd, new IntPtr(-1), 0, 0, 0, 0, SWP_NOSIZE | SWP_NOMOVE | SWP_NOACTIVE | SWP_SHOWWINDOW);

            Margins margins = new Margins { xWidthL = -1 };
            DwmExtendFrameIntoClientArea(_hWnd, ref margins);

            SetWindowLong(_hWnd, GWL_EXSTYLE, WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW);
        }

        private void Start()
        {
            _camera = Camera.main;
            _pixelTex = new Texture2D(1, 1, TextureFormat.ARGB32, false);
            StartCoroutine(GetPixelUnderCursor());
        }

        private void Update()
        {
            if (IsOnPixel)
            {
                SetClickThrough(false);
                return;
            }

            if (_isClickThrough)
                SetClickThrough(true);
        }

        public void SetClickThrough(bool through)
        {
            _isClickThrough = true;
            if (through)
            {
                SetWindowLong(_hWnd, GWL_EXSTYLE, WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW);
                return;
            }
            SetWindowLong(_hWnd, GWL_EXSTYLE, WS_EX_LEFT | WS_EX_TOOLWINDOW);
        }

        private IEnumerator GetPixelUnderCursor()
        {
            while (Application.isPlaying)
            {
                yield return new WaitForEndOfFrame();
                Vector2 mousePos = Input.mousePosition;

                if (_camera.pixelRect.Contains(mousePos))
                {
                    try
                    {
                        _pixelTex.ReadPixels(new Rect(mousePos, Vector2.one), 0, 0);
                        IsOnPixel = _pixelTex.GetPixel(0, 0).a >= OpaqueThreshold;
                        continue;
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError(ex.Message);
                    }
                }
                IsOnPixel = false;
            }
            yield return null;
        }
#endif
    }
}