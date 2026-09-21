# Atividade 2 - CG_N2_4: Spline

Curva de **Bézier** cúbica (4 pontos de controle) com pontos de controle móveis pelo teclado.

## Implementação

`Spline.cs` herda de `Objeto`. A curva é calculada por uma **matriz de pesos de Bernstein**:

```
B(i,n)(t) = C(n,i) * t^i * (1-t)^(n-i)
```

`BezierMatrizPeso()` monta uma matriz com uma linha por ponto calculado e uma coluna por ponto
de controle. `Atualizar()` é só o produto dessa matriz pelos pontos de controle.

A separação entre os dois métodos é o ponto central do desenho: **mover um ponto de controle não
altera os pesos** (só refaz o produto), enquanto **mudar a quantidade de pontos calculados sim**
(refaz a matriz antes). Não é usado nenhum comando de spline do OpenGL.

Estrutura de objetos, com as classes que o enunciado pede:
- a própria `Spline` guarda os pontos da curva (`LineStrip`, **amarelo**);
- o poliedro de controle são **3 `SegReta`** ciano, um por par de pontos vizinhos — 3 segmentos
  para 4 pontos, porque um poliedro de controle não fecha;
- cada ponto de controle é um `Ponto` filho; o selecionado fica **vermelho**.

O vetor `ptosControle` é a fonte da verdade das posições; os `SegReta` e os `Ponto` são só o
desenho dela. Ao mover o ponto `i`, apenas os segmentos que o têm como extremo (o que chega,
`i-1`, e o que sai, `i`) são atualizados.

O construtor devolve o cursor de rótulos (`_rotulo = rotuloAtual`) ao `Mundo`: rótulo repetido
faz o grafo de cena lançar exceção ao ser percorrido.

## Teclas

| Tecla | Ação |
|---|---|
| `Espaço` | próximo ponto de controle (fica vermelho) |
| `C` / `B` | mover o ponto selecionado para cima / baixo |
| `E` / `D` | mover o ponto selecionado para esquerda / direita |
| `+` | aumentar a quantidade de pontos calculados (máx. 100) |
| `,` | diminuir a quantidade de pontos calculados (mín. 2) |
| `Tab` | percorrer o grafo de cena (apoio; movido do Espaço) |
| `Esc` | sair |

A aplicação inicia com 10 pontos calculados, no meio da faixa: `,` grosseia a curva até virar
quase o próprio poliedro de controle, e `+` refina até ela ficar lisa.
