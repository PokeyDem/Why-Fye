using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NextLevelButtonBehaviour : MonoBehaviour
{
    [SerializeField] private float transitionSpeed;
    [SerializeField] private Image buttonImage;
    [SerializeField] private Vector3 initialScale;
    [SerializeField] private Vector3 targetScale;
    [SerializeField] private float initialAlpha;
    [SerializeField] private float targetAlpha;
    [SerializeField] private float snapMargin;
    
    private bool _isTransitioning;
    private float _t;

    private void Update()
    {
        if (_isTransitioning)
        {
            buttonImage.transform.localScale = Vector3.Lerp(buttonImage.transform.localScale, targetScale, transitionSpeed * Time.deltaTime);
            if (buttonImage.transform.localScale.x <= targetScale.x + snapMargin)
            {
                buttonImage.transform.localScale = targetScale;
                _isTransitioning = false;
            }
        }
    }
    
    private void StartTransition()
    {
        buttonImage.transform.localScale = initialScale;
        
        var color = buttonImage.color;
        color.a = initialAlpha;
        buttonImage.color = color;
        
        _isTransitioning = true;
    }
    
}
