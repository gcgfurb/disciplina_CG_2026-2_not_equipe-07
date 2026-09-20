# Atividade 2 - CG_N2_3: Sr. Palito

Segmento de reta que virou boneco: nasce com os pés na origem e a cabeça em raio 0.5 / 45 graus.

## Implementação

`SrPalito.cs` herda de `Objeto` e é uma **composição no grafo de cena**, usando as classes que o
enunciado pede como base:

- 5 `SegReta` filhos: tronco, perna esquerda, perna direita, braço esquerdo e braço direito;
- 1 `Circulo` filho para a cabeça (a mesma classe criada no exercício 1).

O próprio `SrPalito` não tem geometria — ele é o nó pai que agrupa e reposiciona os filhos.
Cada filho é criado com `ref _rotulo`, repassando o cursor de rótulos: rótulo repetido faz o
grafo de cena lançar exceção ao ser percorrido.

### Geometria

Um helper `Corpo(t, s)` posiciona qualquer ponto do corpo: `t` caminha dos pés (0) até o centro
da cabeça (1) na direção do ângulo, e `s` desloca lateralmente (ângulo + 90). Tudo sai de
`Matematica.GerarPtosCirculo` da `CG_Biblioteca`, inclusive a perpendicular — nenhum `sin`/`cos`
escrito à mão.

`ptoCabeca = ptoPe + GerarPtosCirculo(angulo, raio)` é recalculado a cada alteração, então a
cabeça acompanha os pés, o ângulo e o tamanho automaticamente.

### Nota sobre a classe Circulo

`Circulo` ganhou uma sobrecarga `Atualizar(raio, ptoDeslocamento)`. A original
`Atualizar(ptoDeslocamento)` continua existindo com a mesma assinatura; a sobrecarga é
necessária porque as teclas A/S mudam o tamanho do boneco e a cabeça precisa crescer junto.

## Teclas

| Tecla | Ação |
|---|---|
| `Q` / `W` | mover para a esquerda / direita |
| `A` / `S` | diminuir / aumentar o tamanho (raio) |
| `Z` / `X` | girar (ângulo) |
| `Espaço` | percorrer o grafo de cena — mostra a BBox de cada parte do boneco |
| `T` | imprimir o objeto selecionado e sua BBox |
| `Esc` | sair |
