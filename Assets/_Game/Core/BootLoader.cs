using UnityEngine;
using UnityEngine.SceneManagement;

namespace Chameleon.Core
{
    public sealed class BootLoader : MonoBehaviour
    {
        private void Start()
        {
            SceneManager.LoadScene("02_PrototypeArena");
        }
    }
}
