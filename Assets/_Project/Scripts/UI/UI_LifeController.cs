using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_LifeController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Image _lifeBar;

    public void UpdateLifeBar(float _hp, float _maxHp)
    {
        _lifeBar.fillAmount = _hp / _maxHp; // Va da 0 a 1
    }
}
