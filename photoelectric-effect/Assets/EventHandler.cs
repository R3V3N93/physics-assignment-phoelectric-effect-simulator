using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EventHandler : MonoBehaviour
{
    public static EventHandler obj;
    [SerializeField] public TMP_InputField frequency;
    [SerializeField] public TMP_InputField thresholdFrequency;
    [SerializeField] public TMP_InputField intensity;
    [SerializeField] public TextMeshProUGUI maxKinetic;
    void Awake()
    {
        obj = this;
    }
}
