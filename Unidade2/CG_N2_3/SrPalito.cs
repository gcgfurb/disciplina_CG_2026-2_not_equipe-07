using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;

namespace gcgcg
{
  /// <summary>
  /// Sr. Palito: composicao de objetos graficos filhos, conforme o enunciado pede
  /// ("usem como base as classes SegReta.cs e Circulo.cs").
  /// Sao 5 SegReta (tronco, 2 pernas, 2 bracos) e 1 Circulo (cabeca).
  /// Nasce com os "pes" na origem e a "cabeca" em raio 0.5 / angulo 45 graus.
  /// </summary>
  internal class SrPalito : Objeto
  {
    private double angulo = 45;
    private double raio = 0.5;
    private readonly Ponto4D ptoPe = new(0, 0, 0);
    private Ponto4D ptoCabeca = new(0, 0, 0);

    private const double fracaoRaioCabeca = 0.15;

    // Fracoes ao longo do corpo: 0 = pes, 1 = centro da cabeca.
    private const double tQuadril = 0.40;   // pernas ocupam 40% do corpo
    private const double tOmbro = 0.72;     // ombro logo abaixo do pescoco
    private const double tMao = 0.55;       // maos um pouco abaixo do ombro
    private const double sPe = 0.18;        // abertura das pernas
    private const double sMao = 0.26;       // abertura dos bracos

    private readonly Circulo cabeca;
    private readonly SegReta tronco;
    private readonly SegReta pernaEsq;
    private readonly SegReta pernaDir;
    private readonly SegReta bracoEsq;
    private readonly SegReta bracoDir;

    public SrPalito(Objeto _paiRef, ref char _rotulo) : base(_paiRef, ref _rotulo)
    {
      // O SrPalito e o no pai no grafo de cena. Ele guarda apenas os pontos extremos
      // do boneco, para que a sua BBox envolva a figura inteira (os filhos tem, cada um,
      // a BBox so da sua propria parte). Sao pontos de tamanho 1, coincidentes com as
      // pontas dos SegReta e com o centro da cabeca.
      PrimitivaTipo = PrimitiveType.Points;
      PrimitivaTamanho = 1;

      Shader shaderCorpo = new("Shaders/shader.vert", "Shaders/shaderCiano.frag");
      Shader shaderCabeca = new("Shaders/shader.vert", "Shaders/shaderAmarela.frag");

      // Os filhos nascem em posicoes provisorias; Atualizar() coloca todos no lugar.
      // "ref _rotulo" repassa o cursor de rotulos: rotulo repetido quebra o grafo de cena.
      Ponto4D zero = new(0, 0, 0);
      pernaEsq = new SegReta(this, ref _rotulo, zero, zero) { ShaderObjeto = shaderCorpo };
      pernaDir = new SegReta(this, ref _rotulo, zero, zero) { ShaderObjeto = shaderCorpo };
      tronco = new SegReta(this, ref _rotulo, zero, zero) { ShaderObjeto = shaderCorpo };
      bracoEsq = new SegReta(this, ref _rotulo, zero, zero) { ShaderObjeto = shaderCorpo };
      bracoDir = new SegReta(this, ref _rotulo, zero, zero) { ShaderObjeto = shaderCorpo };
      cabeca = new Circulo(this, ref _rotulo, fracaoRaioCabeca * raio)
      {
        PrimitivaTipo = PrimitiveType.LineLoop,
        PrimitivaTamanho = 1,
        ShaderObjeto = shaderCabeca
      };

      Atualizar();
    }

    /// <summary>
    /// Ponto do corpo: "t" caminha dos pes (0) ate o centro da cabeca (1) na direcao
    /// do angulo; "s" desloca lateralmente (angulo + 90). Tudo sai da CG_Biblioteca.
    /// </summary>
    private Ponto4D Corpo(double t, double s)
    {
      return ptoPe + Matematica.GerarPtosCirculo(angulo, t * raio)
                   + Matematica.GerarPtosCirculo(angulo + 90, s * raio);
    }

    public void Atualizar()
    {
      ptoCabeca = ptoPe + Matematica.GerarPtosCirculo(angulo, raio);

      Ponto4D quadril = Corpo(tQuadril, 0);
      Ponto4D ombro = Corpo(tOmbro, 0);
      Ponto4D pescoco = Corpo(1.0 - fracaoRaioCabeca, 0);

      pernaEsq.PontosAlterar(Corpo(0.0, -sPe), 0);
      pernaEsq.PontosAlterar(quadril, 1);

      pernaDir.PontosAlterar(Corpo(0.0, sPe), 0);
      pernaDir.PontosAlterar(quadril, 1);

      tronco.PontosAlterar(quadril, 0);
      tronco.PontosAlterar(pescoco, 1);

      bracoEsq.PontosAlterar(ombro, 0);
      bracoEsq.PontosAlterar(Corpo(tMao, -sMao), 1);

      bracoDir.PontosAlterar(ombro, 0);
      bracoDir.PontosAlterar(Corpo(tMao, sMao), 1);

      // A cabeca acompanha o tamanho do boneco.
      cabeca.Atualizar(fracaoRaioCabeca * raio, ptoCabeca);

      // Extremos do boneco: definem a BBox do objeto pai.
      base.pontosLista =
      [
        Corpo(0.0, -sPe), Corpo(0.0, sPe),
        Corpo(tMao, -sMao), Corpo(tMao, sMao),
        ptoCabeca
      ];
      base.ObjetoAtualizar();
    }

    public void AtualizarPe(double peInc)
    {
      ptoPe.X += peInc;
      Atualizar();
    }

    public void AtualizarRaio(double raioInc)
    {
      raio += raioInc;
      if (raio < 0.05) raio = 0.05;
      Atualizar();
    }

    public void AtualizarAngulo(double anguloInc)
    {
      angulo = (angulo + anguloInc + 360.0) % 360.0;
      Atualizar();
    }

#if CG_DEBUG
    public override string ToString()
    {
      System.Console.WriteLine("__________________________________ \n");
      string retorno;
      retorno = "__ Objeto SrPalito _ Raio: " + raio + " _ Angulo: " + angulo +
                " _ Pe: (" + ptoPe.X + ", " + ptoPe.Y + ")" +
                " _ Cabeca: (" + ptoCabeca.X + ", " + ptoCabeca.Y + ")\n";
      retorno += base.ImprimeToString();
      return retorno;
    }
#endif

  }
}
