using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using System.Collections.Generic;

namespace gcgcg
{
  internal class Circulo : Objeto
  {
    private double raio;
    private const int qtdPontos = 72;   // 360 / 72 ==> um ponto a cada 5 graus

    public Circulo(Objeto _paiRef, ref char _rotulo, double _raio) :
      this(_paiRef, ref _rotulo, _raio, new Ponto4D(0, 0, 0))
    {

    }

    public Circulo(Objeto _paiRef, ref char _rotulo, double _raio, Ponto4D ptoDeslocamento) : base(_paiRef, ref _rotulo)
    {
      PrimitivaTipo = PrimitiveType.Points;
      PrimitivaTamanho = 5;
      raio = _raio;

      Atualizar(ptoDeslocamento);
    }

    /// <summary> Sobrecarga: muda o raio junto com a posicao (usada pelo Sr. Palito ao crescer). </summary>
    public void Atualizar(double _raio, Ponto4D ptoDeslocamento)
    {
      raio = _raio;
      Atualizar(ptoDeslocamento);
    }

    public void Atualizar(Ponto4D ptoDeslocamento)
    {
      double passoAngulo = 360.0 / qtdPontos;
      List<Ponto4D> pontosCirculo = new(qtdPontos);
      for (int i = 0; i < qtdPontos; i++)
      {
        // Proibido o circle do OpenGL: os pontos saem de sin()/cos() da CG_Biblioteca.
        pontosCirculo.Add(Matematica.GerarPtosCirculo(i * passoAngulo, raio) + ptoDeslocamento);
      }

      // Uma carga só para a GPU, em vez de 72 reconstruções do VBO.
      base.pontosLista = pontosCirculo;
      base.ObjetoAtualizar();
    }

#if CG_DEBUG
    public override string ToString()
    {
      System.Console.WriteLine("__________________________________ \n");
      string retorno;
      retorno = "__ Objeto Circulo _ Raio: " + raio + " _ Pontos: " + qtdPontos +
                " _ Tipo: " + PrimitivaTipo + " _ Tamanho: " + PrimitivaTamanho + "\n";
      retorno += base.ImprimeToString();
      return retorno;
    }
#endif

  }
}
