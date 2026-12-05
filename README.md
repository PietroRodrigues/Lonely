# Lonely

Protótipo de jogo 3D em **terceira pessoa**, desenvolvido com **Unity e C#**, que reúne animação de personagem, exploração de ambientes, terrenos, sistemas de câmera e recursos 3D voltados à jogabilidade.

<!-- MÍDIA:
- inserir GIF ou vídeo curto em docs/media/lonely-gameplay.gif mostrando exploração, movimentação e animações do personagem.
- inserir captura do ambiente 3D em docs/media/lonely-environment.png.
Depois de enviar os arquivos para docs/media/, remova somente os delimitadores HTML que envolvem a galeria abaixo para exibi-la.
-->
<!--
<p align="center">
  <img src="docs/media/lonely-gameplay.gif" alt="Demonstração da jogabilidade de Lonely" width="46%">
  <img src="docs/media/lonely-environment.png" alt="Ambiente 3D de Lonely" width="46%">
</p>
-->

## Visão geral

Lonely é um projeto de desenvolvimento de jogos em Unity centrado em um personagem e em um ambiente 3D. O repositório contém o projeto Unity, uma versão executável para Windows, recursos de modelagem 3D, referências e arquivos de animação.

O projeto inclui uma coleção de animações do personagem, com ações como **parado, agachado, pulando, caindo, voando, mirando, recarregando, segurando uma arma e lançando granadas**, indicando um protótipo com variedade de movimentos e interações. fileciteturn41file0

## Personagem e animação

A animação do personagem é uma parte importante do projeto. O Unity contém recursos FBX importados que abrangem estados de locomoção e ação, incluindo agachar, pular, cair, mirar, manusear armas, recarregar e arremessar. fileciteturn41file0

O projeto também utiliza o pacote **Animation Rigging** do Unity, que oferece ferramentas para rigging de personagens e fluxos de animação procedural. fileciteturn54file0

## Câmera e apresentação visual

O projeto utiliza **Cinemachine 2.8.9** para os sistemas de câmera e **Timeline 1.6.4** para sequências baseadas em linha do tempo. Essas tecnologias permitem controlar a câmera em terceira pessoa e criar sequências cinematográficas ou roteirizadas. fileciteturn54file0

## Ambiente e produção 3D

O repositório contém recursos específicos para modelos 3D e construção de ambientes. Os pacotes **Polybrush** e **Terrain Tools** estão incluídos, permitindo editar geometrias e criar ou modelar terrenos diretamente na engine. fileciteturn54file0

O projeto também mantém uma pasta separada chamada `ModelosBlender`, integrando a criação externa de recursos 3D ao fluxo de produção no Unity.

## Versão executável

O repositório inclui uma versão para Windows chamada `LonelyGame.exe`, acompanhada dos arquivos de execução do Unity na pasta `Bildings/`. Para executar, mantenha o arquivo executável junto de `LonelyGame_Data/`, `MonoBleedingEdge/` e dos demais arquivos de runtime.

## Como executar o projeto

**Versão para Windows:** acesse a [pasta `Bildings/`](https://github.com/PietroRodrigues/Lonely/tree/main/Bildings) e execute `LonelyGame.exe`. Não separe o executável dos arquivos de dados e runtime que o acompanham.

**Unity Editor:** instale o **Unity 2021.3.13f1** e abra a pasta `LonelyGame/` pelo Unity Hub.

<!-- ARTEFATO: se uma versão distribuível for publicada futuramente, adicionar aqui o link para a GitHub Release. A build atualmente versionada está na pasta Bildings/. -->

## Tecnologias

- **Unity 2021.3.13f1** — engine e estrutura do projeto
- **C#** — programação da jogabilidade e dos sistemas do jogo
- **Cinemachine 2.8.9** — gerenciamento de câmera
- **Animation Rigging 1.1.1** — rigging e sistemas de animação de personagens
- **Universal Render Pipeline 12.1.7** — pipeline de renderização
- **Polybrush 1.1.2** — edição de malhas e ambientes
- **Terrain Tools 4.0.3** — criação e edição de terrenos
- **Timeline 1.6.4** — criação de sequências e linhas do tempo
- **TextMeshPro 3.0.6** — renderização de texto
- **Unity Recorder 3.0.3** — ferramentas de gravação e captura
- **Unity Physics** — colisões e interações físicas
- **FBX** — modelos 3D e animações importados
- **Blender** — fluxo externo de modelagem 3D

A versão do Unity está configurada como **2021.3.13f1**. A configuração de pacotes confirma o uso de Cinemachine, Animation Rigging, Polybrush, Terrain Tools, URP, Timeline, TextMeshPro e Recorder. fileciteturn40file0 fileciteturn54file0

## Estrutura do projeto

```text
Lonely/
├── LonelyGame/       # Main Unity project
├── ModelosBlender/   # 3D modeling resources
├── Referencias/      # Development references
├── Bildings/         # Windows build artifacts
└── README.md
```

## Conceitos de desenvolvimento

Lonely demonstra um fluxo de desenvolvimento de jogos 3D que reúne:

- Animação e rigging de personagens
- Sistemas de câmera em terceira pessoa
- Construção de ambientes 3D
- Edição de terrenos
- Produção externa de recursos 3D
- Integração de recursos ao Unity
- Ferramentas de animação e sequências cinematográficas
- Versões executáveis independentes

## Situação atual

Protótipo pessoal de desenvolvimento de jogos. O repositório representa um projeto experimental e um estudo de desenvolvimento, não um jogo comercial finalizado.