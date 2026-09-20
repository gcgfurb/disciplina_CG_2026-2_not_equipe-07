# Atividade 2 - CG_N2_1: Círculo no centro do SRU

Círculo de raio 0.5 no centro do SRU, desenhado com 72 pontos igualmente espaçados.

## Implementação

`Circulo.cs` herda de `Objeto`. Os 72 pontos saem de `Matematica.GerarPtosCirculo(angulo, raio)`
da `CG_Biblioteca`, com passo de **360/72 = 5 graus**. Não é usado o `circle` do OpenGL nem
nenhum `sin`/`cos` escrito à mão.

- `PrimitivaTipo = Points`, `PrimitivaTamanho = 5`
- Os pontos são montados numa `List<Ponto4D>` e atribuídos de uma vez a `base.pontosLista`,
  seguido de um único `ObjetoAtualizar()`. Usar `PontosAdicionar` 72 vezes reconstruiria o
  VBO/VAO 72 vezes, porque `ObjetoAtualizar()` faz `DeleteBuffer` + `GenBuffer` + `BufferData`
  a cada chamada.

## Alterações no Mundo.cs

- Gizmo reduzido aos eixos **+X e +Y**, cada um de comprimento 0.5 (o eixo Z foi removido do
  vetor `_sruEixos` e do `Gizmo_Sru3D`).
- Cor de fundo `GL.ClearColor(0.5f, 0.5f, 0.7f, 1.0f)` e pontos em amarelo puro, conferidos
  contra o executável de referência do professor por amostragem de pixel.
- A cor dos pontos vem do `ShaderObjeto` (shader amarelo). Não existe uniform de cor: a cor é a
  escolha do fragment shader.

## Teclas

| Tecla | Ação |
|---|---|
| `Esc` | sair |
| `Espaço` | percorrer o grafo de cena (apoio) |
| `T` | imprimir o objeto selecionado e sua BBox (apoio) |
