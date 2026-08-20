using UnityEngine;
using UnityEngine.Audio;

namespace UI
{
    public class MenuAudioController : MonoBehaviour
    {
        [SerializeField] private AudioMixerSnapshot menuSnapshot;

        private void Start()
        {
            menuSnapshot.TransitionTo(0f);
        }
    }
}
