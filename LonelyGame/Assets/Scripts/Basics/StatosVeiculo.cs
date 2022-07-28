using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatosVeiculo : MonoBehaviour
{
    public enum TipoVeiculo { Carro, Aviao, Barco, Robo, Moto, Elecoptero, NaveAlienigena , FogueteEspacial, Drone, tanque, Caminhao, Trator }
    public TipoVeiculo tipoVeiculo;

    public float hp;
    public float shild;
    public float hpMax;
    public float shildMax;

    public int bullets;
    public int bombs;
    [HideInInspector]public bool inService;

    [HideInInspector]public int velocidade;
    [HideInInspector]public int altura;
    [HideInInspector]public int altitude;

    [Header("Componentes de Interação")]
    [SerializeField] public Transform[] acentos = null;
    [SerializeField] public Transform saida = null;


}
