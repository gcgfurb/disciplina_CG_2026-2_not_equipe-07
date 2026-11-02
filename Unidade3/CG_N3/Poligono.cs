using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using System.Collections.Generic;

namespace gcgcg
{
  internal class Poligono : Objeto
  {
    public Poligono(Objeto _paiRef, ref char _rotulo, List<Ponto4D> pontosPoligono) : base(_paiRef, ref _rotulo)
    {
      PrimitivaTipo = PrimitiveType.LineLoop;
      PrimitivaTamanho = 1;
      base.pontosLista = pontosPoligono;
      Atualizar();
    }

    private void Atualizar()
    {

      base.ObjetoAtualizar();
    }

    public void PontosRemoverUltimo()
    {
      pontosLista.RemoveAt(pontosLista.Count - 1);
      base.ObjetoAtualizar();
    }

    // A BBox é calculada no espaço global; o pivô precisa estar no espaço do pai.
    private Ponto4D CentroBBoxNoPai()
    {
      ObjetoAtualizar();
      Transformacao4D matrizPai = new Transformacao4D().MultiplicarMatriz(paiRef.ObjetoMatrizGlobal());
      matrizPai.Inversa();
      return matrizPai.MultiplicarPonto(Bbox().ObterCentro);
    }

    public void EscalaBBox(double escala)
    {
      Ponto4D centro = CentroBBoxNoPai();
      MatrizTranslacaoXYZ(-centro.X, -centro.Y, 0);
      MatrizEscalaXYZ(escala, escala, 1);
      MatrizTranslacaoXYZ(centro.X, centro.Y, 0);
    }

    public void RotacaoBBox(double angulo)
    {
      Ponto4D centro = CentroBBoxNoPai();
      MatrizTranslacaoXYZ(-centro.X, -centro.Y, 0);
      MatrizRotacao(angulo);
      MatrizTranslacaoXYZ(centro.X, centro.Y, 0);
    }

#if CG_DEBUG
    public override string ToString()
    {
      System.Console.WriteLine("__________________________________ \n");
      string retorno;
      retorno = "__ Objeto Poligono _ Tipo: " + PrimitivaTipo + " _ Tamanho: " + PrimitivaTamanho + "\n";
      retorno += base.ImprimeToString();
      return retorno;
    }
#endif

  }
}
