# Atividade 2 - CG_N2_4: Spline

Curva de **Bézier** cúbica (4 pontos de controle) com pontos de controle móveis pelo teclado.

## Implementação

`SplineBezier.cs` herda de `Objeto`. A curva é calculada por uma **matriz de pesos de Bernstein**:

```
B(i,n)(t) = C(n,i) * t^i * (1-t)^(n-i)
```

`BezierMatrizPeso()` monta uma matriz com uma linha por ponto calculado e uma coluna por ponto
de controle. `Atualizar()` é só o produto dessa matriz pelos pontos de controle.

A separação entre os dois métodos é o ponto central do desenho: **mover um ponto de controle não
altera os pesos** (só refaz o produto), enquanto **mudar a quantidade de pontos calculados sim**
(refaz a matriz antes). Não é usado nenhum comando de spline do OpenGL.

Estrutura de objetos:
- a própria `SplineBezier` guarda os pontos da curva (`LineStrip`, **amarelo**);
- `poliedroControle` é um `Poligono` filho em `LineStrip` **ciano** — `LineStrip` e não `LineLoop`
  porque um poliedro de controle não deve fechar;
- cada ponto de controle é um `Ponto` filho; o selecionado fica **vermelho**.

O construtor devolve o cursor de rótulos (`_rotulo = rotuloAtual`) ao `Mundo`: rótulo repetido
faz o grafo de cena lançar exceção ao ser percorrido.

## Teclas

| Tecla | Ação |
|---|---|
| `Espaço` | próximo ponto de controle (fica vermelho) |
| `C` / `B` | mover o ponto selecionado para cima / baixo |
| `E` / `D` | mover o ponto selecionado para esquerda / direita |
| `+` | aumentar a quantidade de pontos calculados (máx. 10) |
| `,` | diminuir a quantidade de pontos calculados (mín. 2) |
| `Tab` | percorrer o grafo de cena (apoio; movido do Espaço) |
| `Esc` | sair |

A aplicação inicia já no máximo de pontos calculados, então `,` grosseia a curva e `+` refina de volta.
