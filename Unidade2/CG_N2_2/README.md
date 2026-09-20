# Atividade 2 - CG_N2_2: Primitivas geométricas

Um retângulo desenhado alternadamente com as 7 primitivas geométricas do OpenGL.

## Implementação

Usa a classe `Retangulo` sem alterações. A troca acontece só em `PrimitivaTipo`, que é lido
dentro do `Desenhar` a cada quadro — por isso **não é preciso reconstruir o VBO** ao trocar
de primitiva.

Ordem do ciclo: `Points`, `Lines`, `LineLoop`, `LineStrip`, `Triangles`, `TriangleStrip`, `TriangleFan`.

Com 4 vértices, `Triangles` desenha 1 triângulo (o 4º vértice sobra) e `TriangleStrip`/`TriangleFan`
desenham 2. Esse é o comportamento correto da primitiva, não um defeito.

## Teclas

| Tecla | Ação |
|---|---|
| `Espaço` | próxima primitiva geométrica |
| `Tab` | percorrer o grafo de cena (apoio; movido do Espaço) |
| `Esc` | sair |
