using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;


public class StatosVeiculo : NetworkBehaviour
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

}
