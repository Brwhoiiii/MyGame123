using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;


public class volume : MonoBehaviour
{
    //public Slider volumeSlider;
    public AudioMixer audioMixer;
    // Start is called before the first frame update
    public void OnCloseHandler()
    {
        gameObject.SetActive(false);
    }
    public void SetVolume(float value)
    {
        audioMixer.SetFloat("BGMVolume", value);
    }

}
