using UnityEngine;

namespace Buddy.Screen
{
    public class ScreenManager : MonoBehaviour
    {
        public static ScreenManager Instance;

        private void Awake()
        {
            Instance = this;
        }
    }
}