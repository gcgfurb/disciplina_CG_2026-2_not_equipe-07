# Atividade 3 - CG_N3: Editor Vetorial 2D

Editor de polígonos abertos ou fechados, convexos ou côncavos, usando só teclado e mouse.
O projeto parte do [CG_N3_Exemplo](https://github.com/dalton-reis/disciplina_CG_2026-2_not/tree/main/Unidade3/CG_N3_Exemplo)
do professor e usa a `CG_Biblioteca` sem alterações.

Para executar:

```bash
cd Unidade3/CG_N3
dotnet run
```

## Situação

| # | Questão | Situação |
|---|---|---|
| 1 | Especificação (diagrama de classes) | feito |
| 2 | Polígono: adicionar | feito |
| 3 | Polígono: remover | feito |
| 4 | Vértices: mover | feito |
| 5 | Vértices: remover | feito |
| 6 | Rastro | feito |
| 7 | Aberto/fechado | feito |
| 8 | Cores | feito |
| 9 | Seleção com BBox + Scan Line | feito |
| 10 | Translação | feito |
| 11 | Escala | feito |
| 12 | Rotação | feito |
| 13 | Grafo de cena: selecionar | feito |
| 14 | Grafo de cena: transformação | feito |

## Teclas e mouse

| Entrada | Ação |
|---|---|
| Botão direito | começa um polígono novo (filho do selecionado, se houver) ou adiciona um vértice ao polígono em desenho |
| `Enter` | finaliza o polígono em desenho, que passa a ser o selecionado |
| Botão esquerdo | seleciona o polígono clicado (ou nenhum, se clicar fora) |
| `D` | remove o polígono selecionado e seus filhos |
| `V` (segurar) | o vértice do polígono selecionado mais próximo do mouse acompanha o mouse |
| `E` | remove o vértice do polígono selecionado mais próximo do mouse |
| `P` | alterna o polígono selecionado entre aberto e fechado |
| `R` / `G` / `B` | pinta o polígono selecionado de vermelho / verde / azul |
| Setas | move o polígono selecionado |
| `Home` / `End` | aumenta / diminui o polígono selecionado em relação ao centro da BBox |
| `3` / `4` | gira o polígono selecionado em relação ao centro da BBox (anti-horário / horário) |
| `Esc` | sair |

Teclas de apoio do exemplo do professor, mantidas: `Espaço` percorre o grafo de cena,
`F` imprime o grafo, `T` imprime os vértices e a BBox do selecionado, `M` imprime a matriz,
`I` atribui a identidade à matriz e `N` tira a seleção.

## Implementação

### Desenho do polígono (questões 2 e 6)

O primeiro clique direito cria o polígono com **dois pontos**: o vértice clicado e o ponto do
**rastro**, que segue o mouse a cada quadro. Cada novo clique fixa o rastro onde ele está e cria
outro ponto de rastro. No `Enter`, o ponto do rastro é descartado. Se sobrar menos de dois
vértices (só um clique), o polígono é descartado, porque o editor não aceita objetos com um ponto só.

O rastro é atualizado **antes** de tratar o clique, no mesmo quadro. Assim o vértice fica
exatamente na posição do clique, e não na posição do mouse no quadro anterior.

Enquanto um polígono está sendo desenhado, as teclas de edição (`D`, `V`, `E`, `P`, `R`, `G`, `B`)
ficam bloqueadas, e o clique esquerdo não seleciona nada.

### Coordenadas do mouse

A posição do mouse é convertida para o SRU com `Utilitario.NDC_TelaSRU` e, depois, para o espaço
do objeto com `MatrizGlobalInversa`. Desse modo, mover ou remover vértices (questões 4 e 5) continua
correto depois que as transformações geométricas forem implementadas: os vértices mudam e a matriz
não.

A conversão usa `ClientSize`, e não `FramebufferSize` como no exemplo. O `MousePosition` vem em
coordenadas lógicas da janela. Em telas Retina o framebuffer tem o dobro do tamanho (1600x1600 numa
janela de 800x800), então usar `FramebufferSize` deslocaria todos os cliques.

### Seleção (questão 9)

Usa o `Objeto.ScanLine` da biblioteca, que percorre o grafo de cena a partir do mundo: testa
primeiro a BBox e, se o ponto estiver dentro, conta a paridade das interseções da scan line com as
arestas. Com paridade ímpar, o polígono é selecionado e a BBox aparece. Caso contrário,
`objetoSelecionado` fica `null`. Limitações da rotina da biblioteca:

- um polígono de **dois vértices** não pode ser selecionado (as duas arestas coincidem e a
  paridade é sempre par);
- um polígono **aberto** é testado como se fosse fechado.

### Remover vértices (questão 5)

Usa `Objeto.PontoMaisPerto(..., remover: true)`. Quando o polígono fica com menos de dois vértices,
a própria biblioteca o remove, e a seleção é limpa.

### Transformações (questões 10 a 12)

Só a matriz do objeto muda; os vértices não. As rotinas `MatrizEscalaXYZBBox` e
`MatrizRotacaoZBBox` da biblioteca usam o centro da BBox (global) como se fosse local, então o pivô
sai do lugar depois de uma translação. Por isso o `Poligono` compõe translação, escala/rotação e
translação de volta, com o centro convertido para o espaço do pai.

### Grafo de cena (questões 13 e 14)

O polígono novo vira filho do polígono selecionado (ou do mundo, se nada estiver selecionado).
Os vértices são guardados no espaço do pai, e o desenho acumula as matrizes do grafo, então os filhos
acompanham as transformações do pai. Na seleção, os filhos são testados antes dos pais, para que um
filho desenhado dentro do pai possa ser selecionado.

## Diagrama de classes

[plantuml/CG_N3.puml](plantuml/CG_N3.puml), renderizado em [svg/CG_N3.svg](svg/CG_N3.svg).

## Cena inicial

Mantém os polígonos de teste do exemplo do professor: duas "bandeiras" côncavas (A e C) e um
quadrado (B), filho da bandeira A.
