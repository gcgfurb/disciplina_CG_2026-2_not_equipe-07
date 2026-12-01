//https://github.com/mono/opentk/blob/main/Source/Examples/Shapes/Old/Cube.cs

using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System.Collections.Generic;

namespace gcgcg
{
  /// Cubo de aresta 2 centrado na origem do seu sistema de referência.
  /// Ajustes em relação ao CG_N4_Exemplo:
  /// - desenhado com PrimitiveType.Triangles (2 triângulos por face, 36 vértices). O exemplo usava
  ///   um único TriangleFan com os 24 vértices, que liga o vértice 0 a todos os outros e gera
  ///   triângulos atravessando o cubo, alguns com a orientação invertida (somem com o CullFace);
  /// - cada face tem os cantos em sentido anti-horário vistos de fora do cubo (face da frente para o
  ///   OpenGL), começando pelo canto inferior esquerdo, para a textura ficar "em pé";
  /// - cada vértice leva, além da posição, a normal da face e a coordenada de textura (iluminação e textura);
  /// - o ToString() estava em "#if CG_Debug", diretiva que não existe (a certa é CG_DEBUG).
  internal class Cubo : Objeto
  {
    private static readonly Ponto4D[] vertices =
    {
      new Ponto4D(-1.0, -1.0,  1.0), // 0
      new Ponto4D( 1.0, -1.0,  1.0), // 1
      new Ponto4D( 1.0,  1.0,  1.0), // 2
      new Ponto4D(-1.0,  1.0,  1.0), // 3
      new Ponto4D(-1.0, -1.0, -1.0), // 4
      new Ponto4D( 1.0, -1.0, -1.0), // 5
      new Ponto4D( 1.0,  1.0, -1.0), // 6
      new Ponto4D(-1.0,  1.0, -1.0)  // 7
    };

    // Cantos de cada face vistos de fora: inferior esquerdo, inferior direito, superior direito, superior esquerdo.
    private static readonly (int[] cantos, Vector3 normal)[] faces =
    {
      (new[] { 0, 1, 2, 3 }, Vector3.UnitZ),   // frente  (z = +1)
      (new[] { 5, 4, 7, 6 }, -Vector3.UnitZ),  // fundo   (z = -1)
      (new[] { 1, 5, 6, 2 }, Vector3.UnitX),   // direita (x = +1)
      (new[] { 4, 0, 3, 7 }, -Vector3.UnitX),  // esquerda (x = -1)
      (new[] { 3, 2, 6, 7 }, Vector3.UnitY),   // cima    (y = +1)
      (new[] { 4, 5, 1, 0 }, -Vector3.UnitY)   // baixo   (y = -1)
    };

    // Coordenada de textura (s, t) de cada canto da face, na mesma ordem dos cantos.
    private static readonly Vector2[] texturaCantos =
    {
      new Vector2(0.0f, 0.0f),
      new Vector2(1.0f, 0.0f),
      new Vector2(1.0f, 1.0f),
      new Vector2(0.0f, 1.0f)
    };

    // Cada face (quadrado) vira dois triângulos anti-horários: cantos 0-1-2 e 0-2-3.
    private static readonly int[] triangulosCantos = { 0, 1, 2, 0, 2, 3 };

    // Atributos de cada vértice de pontosLista (mesmo índice).
    private readonly List<Vector3> normais = [];
    private readonly List<Vector2> texturas = [];

    public Cubo(Objeto _paiRef, ref char _rotulo) : base(_paiRef, ref _rotulo)
    {
      PrimitivaTipo = PrimitiveType.Triangles;
      PrimitivaTamanho = 1;

      foreach (var (cantos, normal) in faces)
      {
        foreach (int canto in triangulosCantos)
        {
          base.pontosLista.Add(new Ponto4D(vertices[cantos[canto]]));
          normais.Add(normal);
          texturas.Add(texturaCantos[canto]);
        }
      }

      Atualizar();
    }

    private void Atualizar()
    {

      base.ObjetoAtualizar();
    }

    // Mesmo formato de vértice do LearnOpenTK (Chapter2): x, y, z, nx, ny, nz, s, t.
    protected override float[] VerticesDados()
    {
      float[] dados = new float[pontosLista.Count * 8];
      for (int i = 0; i < pontosLista.Count; i++)
      {
        int j = i * 8;
        dados[j] = (float)pontosLista[i].X;
        dados[j + 1] = (float)pontosLista[i].Y;
        dados[j + 2] = (float)pontosLista[i].Z;
        dados[j + 3] = normais[i].X;
        dados[j + 4] = normais[i].Y;
        dados[j + 5] = normais[i].Z;
        dados[j + 6] = texturas[i].X;
        dados[j + 7] = texturas[i].Y;
      }
      return dados;
    }

    protected override void VerticesAtributos()
    {
      const int tamanhoVertice = 8 * sizeof(float);
      // layout(location = 0) in vec3 aPosition;
      GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, tamanhoVertice, 0);
      GL.EnableVertexAttribArray(0);
      // layout(location = 1) in vec3 aNormal;
      GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, tamanhoVertice, 3 * sizeof(float));
      GL.EnableVertexAttribArray(1);
      // layout(location = 2) in vec2 aTexCoords;
      GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, tamanhoVertice, 6 * sizeof(float));
      GL.EnableVertexAttribArray(2);
    }

#if CG_DEBUG
    public override string ToString()
    {
      string retorno;
      retorno = "__ Objeto Cubo _ Tipo: " + PrimitivaTipo + " _ Tamanho: " + PrimitivaTamanho + "\n";
      retorno += base.ImprimeToString();
      return (retorno);
    }
#endif

  }
}
