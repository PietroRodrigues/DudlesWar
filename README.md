# DudlesWar — Plane Up Power

Projeto de jogo 3D desenvolvido com **Unity e C#**, com foco em sistemas de controle de aeronave, física de voo e interação entre personagem e veículo.

## Demonstração

<!-- MÍDIA:
- inserir captura da aeronave e do ambiente em docs/media/dudleswar-scene.png.
- inserir GIF ou vídeo em docs/media/dudleswar-flight-demo.gif mostrando decolagem, voo, controle e interação com o veículo.
Depois de enviar os arquivos para docs/media/, remova somente os delimitadores HTML que envolvem a galeria abaixo para exibi-la.
-->
<!--
<p align="center">
  <img src="docs/media/dudleswar-scene.png" alt="Cena do projeto DudlesWar" width="340">
  <img src="docs/media/dudleswar-flight-demo.gif" alt="Demonstração do voo no DudlesWar" width="340">
</p>
-->

## Sistemas identificados no projeto

- **Controle de aeronave:** controle de arfagem, guinada e rolagem, com entrada por teclado e joystick.
- **Modelo de voo:** aplicação de forças em um Rigidbody, cálculo de aceleração, arrasto e sustentação.
- **Motor e flaps:** componentes separados para potência do motor e controle das superfícies móveis.
- **Armamento:** scripts para armas, projéteis e controle de disparo.
- **Personagem e veículos:** componentes para estado do personagem, interação e entrada/saída de veículos.
- **Ambiente aquático:** componentes de flutuação, força de empuxo e gerenciamento do oceano.
- **Interface:** HUD para informações do personagem e do veículo.
- **Câmera:** scripts dedicados ao controle e à órbita da câmera.

## Tecnologias

- **Unity 2021.3.17f1**
- **C#**
- **Unity Physics / Rigidbody**
- **Cinemachine 2.8.9**
- **Animation Rigging 1.1.1**
- **Universal Render Pipeline 12.1.9**
- **ProBuilder 5.0.6**
- **Polybrush 1.1.3**
- **Timeline 1.6.4**
- **TextMeshPro 3.0.6**

As versões estão registradas em `DudlesWar/ProjectSettings/ProjectVersion.txt` e `DudlesWar/Packages/manifest.json`.

## Organização do projeto

```text
DudlesWar/
├── DudlesWar/
│   ├── Assets/
│   │   ├── Scripts/
│   │   │   ├── Ambiente/          # Oceano, flutuação e física ambiental
│   │   │   ├── Armas/             # Classes e tipos de armas
│   │   │   ├── CameraControler/   # Câmera e órbita
│   │   │   ├── Character/         # Estado, física, mecânicas e inventário
│   │   │   ├── Hud/               # Interface do jogador e veículo
│   │   │   └── PlaneControler/    # Controle e física da aeronave
│   │   ├── Scenes/
│   │   ├── Prefabs/
│   │   └── ...
│   ├── Packages/
│   └── ProjectSettings/
└── README.md
```

## Executar no Unity

1. Instale o Unity Hub.
2. Instale a versão **2021.3.17f1**.
3. No Unity Hub, adicione a pasta `DudlesWar/DudlesWar`.
4. Abra o projeto e aguarde a importação dos assets.

<!-- ARTEFATO: caso seja disponibilizada uma build executável, adicionar nesta seção o link para a GitHub Release e informar o sistema operacional suportado. -->

## Situação atual do projeto

Protótipo de desenvolvimento de jogos. O repositório contém sistemas de voo, veículo, personagem e ambiente; a demonstração visual deve ser adicionada para que esses sistemas possam ser avaliados sem abrir o Unity.
