# Atividade 4 - CG_N4: câmera sintética, textura e iluminação

A cena tem dois cubos. O cubo maior fica fixo na origem do SRU e tem a foto da equipe em todas
as faces. O cubo menor orbita em volta dele, girando no sentido anti-horário em torno do eixo Z.
Com o mouse, a câmera gira em volta do cubo maior e continua sempre olhando para o centro dele.
As teclas `0` a `6` trocam a iluminação entre as telas do LearnOpenTK pedidas no enunciado.

O projeto parte do [CG_N4_Exemplo](https://github.com/dalton-reis/disciplina_CG_2026-2_not/tree/main/Unidade4/CG_N4_Exemplo)
do professor. Usa as classes `Cubo` e `Ponto` do exemplo e a `CG_Biblioteca` (`Objeto`, `Camera`,
`Shader`, `Texture`, `Transformacao4D`, `BBox`, `Grafocena`).

Para executar:

```bash
cd Unidade4/CG_N4
dotnet run
```

## Situação

| Gabarito | Situação | Onde |
|---|---|---|
| Ajustes na classe Cubo.cs (1,0) | feito | [Cubo.cs](Cubo.cs) |
| Desenho dos dois cubos na cena (1,0) | feito | `Mundo.OnLoad` |
| "Órbita" do cubo (1,5) | feito | `Mundo.OnUpdateFrame`, `Mundo.CuboMenorPosicionar` |
| Uso correto da textura (1,5) | feito | [Cubo.cs](Cubo.cs), [Shaders/Iluminacao](Shaders/Iluminacao/), `Mundo.OnRenderFrame` |
| Uso correto da iluminação (1,5) | feito | [Shaders/Iluminacao](Shaders/Iluminacao/), `Mundo.IluminacaoConfigurar` |
| Uso do mouse para posicionar a câmera sintética (1,5) | feito | `Mundo.OnUpdateFrame`, `Mundo.CameraAtualizar` |

## Teclas e mouse

| Entrada | Ação |
|---|---|
| `0` | sem iluminação (só a textura) |
| `1` | 2-BasicLighting |
| `2` | 4-LightingMaps |
| `3` | 5-LightCasters-DirectionalLights |
| `4` | 5-LightCasters-PointLights |
| `5` | 5-LightCasters-Spotlight |
| `6` | 6-MultipleLights |
| Arrastar com o botão esquerdo | gira a câmera em volta do cubo maior |
| Roda do mouse | aproxima / afasta a câmera |
| `R` | volta a câmera para a posição inicial |
| `O` | pausa / continua a órbita do cubo menor |
| `F12` | salva um print da janela em `prints/` |
| `H` | mostra a ajuda no console |
| `Esc` | sair |

As teclas `0` a `6` também funcionam no teclado numérico. O título da janela mostra o modo de
iluminação ativo. Do exemplo do professor ficaram as teclas de apoio: `Espaço` percorre o grafo
de cena, `G` imprime o grafo, `P` imprime os dados do objeto selecionado e `M` imprime a matriz.

## Implementação

### Ajustes no Cubo.cs

- **Primitiva.** O exemplo desenhava as 6 faces com um único `TriangleFan` de 24 vértices. O fan
  liga o vértice 0 a todos os outros, então aparecem triângulos atravessando o cubo, alguns com a
  orientação invertida, que somem com o `CullFace`. Agora cada face vira dois triângulos
  (`PrimitiveType.Triangles`, 36 vértices).
- **Orientação.** Cada face lista os cantos no sentido anti-horário vistos de fora do cubo, que é
  a face da frente para o OpenGL. A lista começa pelo canto inferior esquerdo, para a foto ficar em
  pé e sem espelhar nas seis faces (ver os prints das faces abaixo).
- **Normal e textura por vértice.** Cada vértice tem `x, y, z, nx, ny, nz, s, t`, o mesmo formato
  do LearnOpenTK (Chapter2). As locations são 0 = posição, 1 = normal e 2 = coordenada de textura.
- **ToString.** O `ToString()` estava dentro de `#if CG_Debug`, diretiva que não existe (a certa é
  `CG_DEBUG`). Por isso a tecla `P` imprimia só `gcgcg.Cubo`.

### Alteração na CG_Biblioteca

O `Objeto.ObjetoAtualizar()` montava o VBO só com `x, y, z` e não tinha nenhum método virtual.
Assim, uma subclasse não conseguia mandar a normal e a coordenada de textura para a GPU. O trecho
foi separado em dois métodos virtuais:

- `VerticesDados()`: monta o vetor de floats do VBO;
- `VerticesAtributos()`: chama os `VertexAttribPointer` do VAO.

O padrão continua igual ao de antes (só posição na location 0). Por isso as atividades das Unidades
2 e 3 não mudam, e todas continuam compilando. O `Cubo` sobrescreve os dois métodos. Como o
`ObjetoAtualizar()` é chamado de novo a cada transformação, a normal e a textura não se perdem quando
o cubo é transformado.

### Dois cubos e órbita

O cubo menor é **filho** do cubo maior no grafo de cena. A matriz dele é montada pelas rotinas da
biblioteca como `Rz(θ) · T(2.5, 0, 0) · S(0.35)`. A cada quadro, `MatrizRotacao(45° · Δt)`
pré-multiplica mais uma rotação em Z. Por isso o cubo gira em volta do eixo Z do pai (o centro do
cubo maior), e não em volta do próprio centro. O ângulo positivo dá o sentido anti-horário visto do
+Z. A velocidade não depende do FPS. O eixo Z (azul) do gizmo foi aumentado para aparecer fora do
cubo maior.

### Textura

As imagens ficam em [Imagens/](Imagens/) e são carregadas com `Texture.LoadFromFile` da biblioteca:

| Arquivo | Unidade de textura | Uso |
|---|---|---|
| `equipe.jpg` | 0 | foto da equipe, mapa difuso do cubo maior |
| `ceu_estrelado.jpg` | 1 | foto de céu estrelado com a Via Láctea, mapa difuso do cubo menor |
| `especular.png` | 2 | mapa especular dos dois cubos: moldura brilhante e interior quase fosco |

A foto do céu é *Milky Way and starry night sky*, de NPS/Jacob W. Frank (U.S. National Park
Service), em domínio público
([Wikimedia Commons](https://commons.wikimedia.org/wiki/File:Milky_Way_and_starry_night_sky_(26972689115).jpg)).
Foi recortada só na parte do céu.

Cada cubo tem o seu programa de shader para cada modo de iluminação, com `material.diffuse`
apontando para a sua unidade de textura. A cada quadro o `Mundo` vincula as três texturas
(`Texture.Use`) antes de desenhar o grafo de cena.

Sobre o `GL.Enable` do enunciado: `GL.Enable(EnableCap.Texture2D)` e `GL.Enable(EnableCap.Lighting)`
são do pipeline fixo e não existem no perfil core do OpenGL 3.3+ (o macOS só tem o core e dá
`GL_INVALID_ENUM`). Textura e iluminação são feitas nos shaders, como no LearnOpenTK. Os `GL.Enable`
usados são `DepthTest` (teste de profundidade) e `CullFace` (descarta as faces de trás).

### Iluminação

Os fragment shaders em [Shaders/Iluminacao](Shaders/Iluminacao/) têm os nomes dos exemplos do
LearnOpenTK e seguem o código deles. O vertex shader [iluminacao.vert](Shaders/Iluminacao/iluminacao.vert)
é comum a todos e passa `FragPos`, `Normal` (com a matriz normal) e `TexCoords` no espaço do mundo.

| Tecla | Shader | Luz |
|---|---|---|
| `0` | `0-SemIluminacao.frag` | nenhuma, só `texture(material.diffuse, TexCoords)` |
| `1` | `2-BasicLighting.frag` | Phong (ambiente 0.1, difusa, especular 0.5, brilho 32) com luz branca em `lightPos`; a cor do objeto vem da textura |
| `2` | `4-LightingMaps.frag` | Phong com mapa difuso e mapa especular |
| `3` | `5-LightCasters-DirectionalLights.frag` | luz direcional `(-0.2, -1, -0.3)`, sem posição |
| `4` | `5-LightCasters-PointLights.frag` | luz pontual em `lightPos`, com atenuação |
| `5` | `5-LightCasters-Spotlight.frag` | holofote na câmera, apontando para o centro do cubo; cone de 12.5° com borda suave até 17.5° |
| `6` | `6-MultipleLights.frag` | 1 direcional + 4 pontuais + 1 holofote na câmera |

Os valores (ambiente, difusa, especular, brilho e ângulos do holofote) são os dos exemplos. Duas
adaptações:

- o cubo daqui tem aresta 2 e o do LearnOpenTK tem aresta 1. As posições das luzes foram
  multiplicadas por 2 (`lightPos = (2.4, 2.0, 4.0)`). A atenuação é a da tabela do LearnOpenGL para
  o dobro do alcance: `kc = 1`, `kl = 0.045`, `kq = 0.0075` (lá era `0.09` e `0.032`);
- no `5-LightCasters-DirectionalLights` original o `viewDir` é `normalize(viewPos)`, sem subtrair a
  posição do fragmento. Aqui ficou `normalize(viewPos - FragPos)`, como nos outros exemplos.

As luzes com posição aparecem como pontos brancos (objetos `Ponto` do exemplo), como as "lâmpadas"
do LearnOpenTK. Os comentários dos shaders estão sem acento porque o compilador GLSL do macOS recusa
caracteres fora do ASCII.

### Câmera sintética

A câmera fica numa esfera em volta do centro do cubo maior (o centro da `BBox` dele). Arrastar o
mouse com o botão esquerdo muda o `Yaw` e o `Pitch` da `Camera` da biblioteca, que recalcula o vetor
`Front`. A posição vem de:

```text
Position = centro - Front * distância
```

Assim o `GetViewMatrix()` (`LookAt(Position, Position + Front, Up)`) sempre olha para o centro do
cubo. A roda do mouse muda a distância (de 4 a 20). O `Pitch` é limitado a ±89° pela própria
`Camera`. O `OnResize` atualiza o `AspectRatio`, o que o exemplo não fazia.

## Prints

Gerados pelo próprio programa: `dotnet run -- --prints imgs` percorre um roteiro fixo, salva um
print por passo e fecha (ver [Captura.cs](Captura.cs)).

| `0` sem iluminação | `1` BasicLighting | `2` LightingMaps | `3` DirectionalLights |
|---|---|---|---|
| ![modo 0](imgs/modo0.png) | ![modo 1](imgs/modo1.png) | ![modo 2](imgs/modo2.png) | ![modo 3](imgs/modo3.png) |

| `4` PointLights | `5` Spotlight | `6` MultipleLights |
|---|---|---|
| ![modo 4](imgs/modo4.png) | ![modo 5](imgs/modo5.png) | ![modo 6](imgs/modo6.png) |

Reflexo especular, com a câmera na direção em que a luz reflete na face da frente. No `1` o
especular é igual na face toda. No `2` ele vem do mapa especular, então a moldura brilha mais que a
foto.

| `1` BasicLighting | `2` LightingMaps |
|---|---|
| ![especular 1](imgs/especular_modo1.png) | ![especular 2](imgs/especular_modo2.png) |

Órbita vista de frente (do +Z), a 0°, 90°, 180° e 270°: sentido anti-horário.

| 0° | 90° | 180° | 270° |
|---|---|---|---|
| ![0](imgs/orbita_000.png) | ![90](imgs/orbita_090.png) | ![180](imgs/orbita_180.png) | ![270](imgs/orbita_270.png) |

Teste de profundidade, com a câmera no -X: o cubo menor passa na frente e atrás do maior.

| Na frente | Atrás |
|---|---|
| ![frente](imgs/profundidade_frente.png) | ![atrás](imgs/profundidade_atras.png) |

As seis faces do cubo maior: a foto aparece em pé e sem espelhar em todas.

| Frente | Direita | Fundo | Esquerda | Cima | Baixo |
|---|---|---|---|---|---|
| ![face frente](imgs/face_frente.png) | ![face direita](imgs/face_direita.png) | ![face fundo](imgs/face_fundo.png) | ![face esquerda](imgs/face_esquerda.png) | ![face cima](imgs/face_cima.png) | ![face baixo](imgs/face_baixo.png) |

## Diagrama de classes

[plantuml/CG_N4.puml](plantuml/CG_N4.puml)

![CG_N4](https://www.plantuml.com/plantuml/svg/fLRRRXit47tNLx3AoogMX2BHar48aINRA13NXX8RJGqZ6Ase5LCkkIMvYkF4FvC-57tk9-Z7EhmiTxLIBa0W2E3E71uEXtE6VA4DA5Fcd4pFt_uswlnKACXo81m-oD8GdLC30ZgT0j8_8QCaI_57FdO8IJbeJQwKp1JapaB8W7n4FiFIHt81J2IWCasEYJQAYUpsheVZZMHBn3vs8iL5APPodo1tvcDokNX7ZGpUjscva4Wj5NgcEDwnKz6sIxLW1YQ6RG0T2obvDS7GUrCgEFshP0L5tsltJLlkQOFsCE9K5pGjEHn0w3KigTBJHiYldEdsxX0aBDE2C5xcJ40AyaAwV31XWej3Ni0IR8PVCcr-kPB2o77C2EHKsLrFtI2OlNM6S10fi-uLb-0Pdv1ByLB2CccSaxVEgS2Opl2WQMAJvKQd6ohC14zu3tvTBC7GxuRFgMOF7kc7Ns4MV2_00OdfkvAQfKmAK0c8hEGsNqjPBZXjpt1fc5Cc48_eW-w9AO6pXttth_5C9jmWK2LvF9ilGgTIh5XMMhG_zNZMErEEo5mQofIyGiqOdHI0HnKrr69tc5V0DtR32ajv8mz17_4la9KebgqDaIklEKTIeFmPy6Dl6gQQ92aLq2VR_vns-WuLgd3xp_PlsIVfzhFDJuzGp5HXLU3c5IxY7ax0Sd4BrYAtHxIlyGt5nLDgAzWLxsWMwpvYLk012PBVtlN93KsDLCzx4OdddWEBAWZ-IWT1fYttit58jeqBSypcT1LxJPyeQNpnf6jGlL1zDo7O6IobTYNXf1FYgFqJJF-YD06pt-_SJaCkZlpNDoBeayB8EaSzn_TODsLitITimHbcF8L6S_PaOQadfBL8PRMaskO6TXh9Q5Rbo5Tf8AkADlYyzGjA-S6SMVuPrLIihS808G_d2bOsXjSAX5xPWqTbZMPzqkfsBPOBDzbDudR6xs_-ICnzR0vzOZuqFnuEjusAvrIdmC5ow2Q7RdBeRt2Wo6qWNsrJLNRdD9UebAIbw20il_6wd3Gps04H6eGG76SA3tNF-WRUxrm1IC1CkcxPpkIcPJcdveRHzsulzoumFnpLVdmPlCErC9Q3g7e7iPxyPxX4uuvY8x1N4-uYFsESec3CUgVLDU_U8tAjQL8APch7DNuTJ62hbABzv4JUMv5LBvpXS1pQfd-m30PZqdtMzQ-DXkdduN3K3I8_9XnRfRka6v1m8JVcFE_6-1lMfzqgDwvx3WQVnfLqFNtJ4kHPXO1pes1NZA-bRY82RSFYTjluRcUbu-wFXJH6vlO22M-iIs8VNYHtRvVjltufhELWTgyU8KdcPBkan5ujmqvzFRp08Ju-E_y3 "CG_N4")
