using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using System;
using System.Collections.Generic;

namespace gcgcg
{
  /// <summary>
  /// Spline de Bezier (curva cubica: 4 pontos de controle).
  /// A curva sai da matriz de pesos de Bernstein; o OpenGL nao calcula nada.
  /// </summary>
  internal class SplineBezier : Objeto
  {
    private int ptoSelecionado = 0;
    private char rotuloAtual;
    private readonly int splineQtdPtoMax = 10;
    private int splineQtdPto = 10;
    private const int splineQtdPtoMin = 2;
    private const int qtdPtosControle = 4;   // cubica

    private Poligono poliedroControle;
    private Ponto[] pontosControleObj;
    private double[,] matrizPeso;

    private readonly Shader shaderPtoNormal = new("Shaders/shader.vert", "Shaders/shaderBranca.frag");
    private readonly Shader shaderPtoSelecionado = new("Shaders/shader.vert", "Shaders/shaderVermelha.frag");

    public SplineBezier(Objeto _paiRef, ref char _rotulo) : base(_paiRef, ref _rotulo)
    {
      PrimitivaTipo = PrimitiveType.LineStrip;
      PrimitivaTamanho = 2;

      rotuloAtual = _rotulo;
      PoliedroControle();
      PontosControle();
      _rotulo = rotuloAtual;    // devolve o cursor de rotulos ao Mundo: rotulo repetido quebra o grafo de cena

      BezierMatrizPeso();
      Atualizar();
    }

    /// <summary> Poliedro de controle: LineStrip (nao pode fechar) em ciano. </summary>
    private void PoliedroControle()
    {
      // Partida nos 4 cantos: a curva nasce como uma cupula, igual ao gabarito.
      List<Ponto4D> ptos =
      [
        new Ponto4D(-0.5, -0.5, 0),   // inferior esquerdo
        new Ponto4D(-0.5,  0.5, 0),   // superior esquerdo
        new Ponto4D( 0.5,  0.5, 0),   // superior direito
        new Ponto4D( 0.5, -0.5, 0)    // inferior direito
      ];
      poliedroControle = new Poligono(this, ref rotuloAtual, ptos)
      {
        PrimitivaTipo = PrimitiveType.LineStrip,
        PrimitivaTamanho = 1,
        ShaderObjeto = new Shader("Shaders/shader.vert", "Shaders/shaderCiano.frag")
      };
    }

    /// <summary> Um objeto Ponto por ponto de controle; o selecionado fica vermelho. </summary>
    private void PontosControle()
    {
      pontosControleObj = new Ponto[qtdPtosControle];
      for (int i = 0; i < qtdPtosControle; i++)
      {
        Ponto4D pc = poliedroControle.PontosId(i);
        pontosControleObj[i] = new Ponto(this, ref rotuloAtual, new Ponto4D(pc.X, pc.Y, 0))
        {
          PrimitivaTipo = PrimitiveType.Points,
          PrimitivaTamanho = 12,
          ShaderObjeto = (i == ptoSelecionado) ? shaderPtoSelecionado : shaderPtoNormal
        };
      }
    }

    /// <summary>
    /// Matriz de pesos de Bernstein: uma linha por ponto calculado, uma coluna por ponto de controle.
    /// B(i,n)(t) = C(n,i) * t^i * (1-t)^(n-i).  So depende de splineQtdPto, nao das posicoes.
    /// </summary>
    private void BezierMatrizPeso()
    {
      int n = qtdPtosControle - 1;
      double[] binomial = new double[n + 1];
      binomial[0] = 1;
      for (int i = 1; i <= n; i++)
        binomial[i] = binomial[i - 1] * (n - i + 1) / i;

      matrizPeso = new double[splineQtdPto, n + 1];
      for (int k = 0; k < splineQtdPto; k++)
      {
        double t = (splineQtdPto == 1) ? 0.0 : (double)k / (splineQtdPto - 1);
        for (int i = 0; i <= n; i++)
          matrizPeso[k, i] = binomial[i] * Math.Pow(t, i) * Math.Pow(1 - t, n - i);
      }
    }

    /// <summary> Produto matriz de pesos x pontos de controle. </summary>
    public void Atualizar()
    {
      int n = qtdPtosControle - 1;
      List<Ponto4D> curva = new(splineQtdPto);
      for (int k = 0; k < splineQtdPto; k++)
      {
        double x = 0, y = 0;
        for (int i = 0; i <= n; i++)
        {
          Ponto4D pc = poliedroControle.PontosId(i);
          x += matrizPeso[k, i] * pc.X;
          y += matrizPeso[k, i] * pc.Y;
        }
        curva.Add(new Ponto4D(x, y, 0));
      }
      base.pontosLista = curva;
      base.ObjetoAtualizar();
    }

    /// <summary> proximo=true troca o ponto selecionado; senao move o selecionado por ptoInc. </summary>
    public void AtualizarSpline(Ponto4D ptoInc, bool proximo)
    {
      if (proximo)
      {
        pontosControleObj[ptoSelecionado].ShaderObjeto = shaderPtoNormal;
        ptoSelecionado = (ptoSelecionado + 1) % qtdPtosControle;
        pontosControleObj[ptoSelecionado].ShaderObjeto = shaderPtoSelecionado;
        return;   // so muda a cor: a curva nao mudou
      }

      Ponto4D pAtual = poliedroControle.PontosId(ptoSelecionado);
      Ponto4D pNovo = new(pAtual.X + ptoInc.X, pAtual.Y + ptoInc.Y, 0);

      // Instancias separadas: compartilhar uma so aliasaria as duas listas de pontos.
      poliedroControle.PontosAlterar(new Ponto4D(pNovo.X, pNovo.Y, 0), ptoSelecionado);
      pontosControleObj[ptoSelecionado].PontosAlterar(new Ponto4D(pNovo.X, pNovo.Y, 0), 0);

      Atualizar();
    }

    /// <summary> Quantidade de pontos calculados na curva; os pesos dependem dela. </summary>
    public void SplineQtdPto(int inc)
    {
      int novo = splineQtdPto + inc;
      if (novo < splineQtdPtoMin) novo = splineQtdPtoMin;
      if (novo > splineQtdPtoMax) novo = splineQtdPtoMax;
      if (novo == splineQtdPto) return;

      splineQtdPto = novo;
      BezierMatrizPeso();
      Atualizar();
    }

#if CG_DEBUG
    public override string ToString()
    {
      System.Console.WriteLine("__________________________________ \n");
      string retorno;
      retorno = "__ Objeto SplineBezier _ Pontos calculados: " + splineQtdPto + "/" + splineQtdPtoMax +
                " _ Pontos de controle: " + qtdPtosControle +
                " _ Selecionado: " + ptoSelecionado + "\n";
      retorno += base.ImprimeToString();
      return retorno;
    }
#endif

  }
}
