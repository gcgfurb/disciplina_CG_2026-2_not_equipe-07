# Atividade 2 - CG_N2_5: BBox dos círculos (joystick virtual)

Dois círculos: o centro do menor pode ser movido, mas nunca sai do círculo maior.

## Implementação

O teste de contenção é feito **nesta ordem**, como pede o enunciado:

1. **BBox interna** do círculo maior — o *quadrado inscrito*, cujo meio-lado é
   `Matematica.GerarPtosCirculoSimetrico(raioMaior)` (= `r * cos 45°`). Teste barato,
   só comparações. Como os quatro cantos do quadrado inscrito estão **sobre** o círculo,
   estar dentro do quadrado implica, por construção, estar dentro do círculo: é um aceite
   rápido exato, não uma aproximação.
2. Só quando o ponto cai na coroa entre o quadrado e o círculo, a **distância euclidiana ao
   quadrado** (`Matematica.DistanciaQuadrado`), comparada com `raio * raio`. Sem raiz
   quadrada — comparar os quadrados dá o mesmo resultado e evita o `sqrt`.

Atenção: `Matematica.Dentro` também testa Z, então o ponto candidato é criado com `Z = 0`.

Objetos usados: `Circulo` (maior e menor, reaproveitada do exercício 1), `Retangulo` (representação
visual da BBox interna) e `Ponto` (centro do círculo menor). Contornos em branco e o ponto central
em amarelo, conferidos contra o executável de referência.

Raios: maior 0.3 e menor 0.1 — os mesmos do gabarito, medidos pela razão entre o raio e o
comprimento dos eixos na janela dele.

A aplicação inicia com o **círculo maior selecionado**, como o executável de referência. Assim a
BBox automática da biblioteca (circunscrita, amarela, ±0.3) fica visível junto do quadrado inscrito
(branco, ±0.212) — o contraste entre a caixa circunscrita e a inscrita é justamente o ponto do
exercício.

### Posição dos círculos

O joystick está centrado em **(0.3, 0.3)**, ou seja, deslocado do raio do círculo maior em cada
eixo. Com isso o círculo maior fica **tangente aos dois eixos positivos**, encostando na origem —
a mesma posição do executável de referência. O centro é a constante `centroMaior`, usada tanto
para posicionar os quatro objetos quanto como referência no cálculo da distância.

### Sobre comparar com o executável de referência

O binário do professor renderiza, nesta máquina, em **metade da escala e no quadrante inferior
esquerdo**: medindo a janela dele, os eixos dão 12,5% da largura quando deveriam dar 25%, e a
origem cai a 25% da esquerda e 25% do fundo. É o bug de resolução dobrada no macOS que o próprio
`Program.cs` registra num TODO — o `GL.Viewport` recebe o tamanho lógico da janela em vez do
tamanho do framebuffer. Redimensionar a janela não corrige. Este projeto não reproduz esse
comportamento: aqui os eixos medem 25,4% e a origem coincide com o centro da janela.

## Teclas

| Tecla | Ação |
|---|---|
| `C` / `B` | mover o centro do círculo menor para cima / baixo |
| `E` / `D` | mover o centro do círculo menor para esquerda / direita |
| `Espaço` | percorrer o grafo de cena |
| `Esc` | sair |
