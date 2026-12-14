using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

public class PanelSwitcher : MonoBehaviour
{
    [SerializeField] private PanelSlide Panel_Current;
    [SerializeField] private float Speed_Gap = 0.3f;

    private bool _isSwitching;

    public async UniTask SwitchTo(PanelSlide nextPanel, Vector2 exitDirection, Vector2 enterDirection)
    {
        if (_isSwitching == true)
        {
            return;
        }

        if (nextPanel == Panel_Current)
        {
            return;
        }

        _isSwitching = true;

        PanelSlide prevPanel = Panel_Current;

        prevPanel.SlideOut(exitDirection);

        await UniTask.Delay(TimeSpan.FromSeconds(Speed_Gap));

        nextPanel.SlideIn(enterDirection);

        _isSwitching = false;
    }
}