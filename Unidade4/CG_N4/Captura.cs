using OpenTK.Graphics.OpenGL4;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace gcgcg
{
  /// Prints da janela em PNG:
  /// - tecla [F12]: salva o que está na tela em prints/;
  /// - "dotnet run -- --prints [pasta]": percorre um roteiro fixo (cada modo de iluminação, a órbita,
  ///   o teste de profundidade e as faces do cubo), salva um print de cada passo e fecha. Gera as
  ///   imagens do README sem depender do mouse.
  public partial class Mundo
  {
    private bool printSolicitado = false;

    private record RoteiroPasso(string Arquivo, int Modo, float Yaw, float Pitch, float Distancia, double OrbitaAngulo);
    private readonly Queue<RoteiroPasso> roteiro = new();
    private RoteiroPasso roteiroPassoAtual;
    private string roteiroPasta;
    private int roteiroEspera = 10;   // quadros antes do primeiro print (a janela ainda está abrindo)

    private bool RoteiroAtivo => roteiroPasta != null;

    public void RoteiroPrints(string pasta)
    {
      roteiroPasta = pasta;

      // um print por modo de iluminação, com a câmera na posição inicial
      for (int modo = 0; modo < iluminacaoNomes.Length; modo++)
        roteiro.Enqueue(new RoteiroPasso($"modo{modo}.png", modo, cameraYawInicial, cameraPitchInicial, cameraDistanciaInicial, 30.0));

      // reflexo especular: câmera na direção em que a luz principal reflete na face da frente
      roteiro.Enqueue(new RoteiroPasso("especular_modo1.png", 1, -57.5f, 24.0f, cameraDistanciaInicial, 30.0));
      roteiro.Enqueue(new RoteiroPasso("especular_modo2.png", 2, -57.5f, 24.0f, cameraDistanciaInicial, 30.0));

      // órbita vista de frente (do +Z): o cubo menor anda no sentido anti-horário
      for (int angulo = 0; angulo < 360; angulo += 90)
        roteiro.Enqueue(new RoteiroPasso($"orbita_{angulo:000}.png", 2, -90.0f, 0.0f, cameraDistanciaInicial, angulo));

      // teste de profundidade: câmera no -X; o cubo menor passa na frente (180°) e atrás (0°) do maior
      roteiro.Enqueue(new RoteiroPasso("profundidade_frente.png", 2, 0.0f, -10.0f, cameraDistanciaInicial, 180.0));
      roteiro.Enqueue(new RoteiroPasso("profundidade_atras.png", 2, 0.0f, -10.0f, cameraDistanciaInicial, 0.0));

      // as seis faces do cubo maior, sem iluminação, para conferir a orientação da textura
      roteiro.Enqueue(new RoteiroPasso("face_frente.png", 0, -90.0f, 0.0f, 5.0f, 90.0));
      roteiro.Enqueue(new RoteiroPasso("face_direita.png", 0, 180.0f, 0.0f, 5.0f, 90.0));
      roteiro.Enqueue(new RoteiroPasso("face_fundo.png", 0, 90.0f, 0.0f, 5.0f, 90.0));
      roteiro.Enqueue(new RoteiroPasso("face_esquerda.png", 0, 0.0f, 0.0f, 5.0f, 90.0));
      roteiro.Enqueue(new RoteiroPasso("face_cima.png", 0, -90.0f, -89.0f, 5.0f, 90.0));
      roteiro.Enqueue(new RoteiroPasso("face_baixo.png", 0, -90.0f, 89.0f, 5.0f, 90.0));
    }

    /// Aplica o próximo passo do roteiro antes de desenhar o quadro. Retorna true se o quadro deve ser salvo.
    private bool RoteiroAplicar()
    {
      if (!RoteiroAtivo)
        return false;
      if (roteiroEspera > 0)
      {
        roteiroEspera--;
        return false;
      }
      if (roteiro.Count == 0)
      {
        Close();
        return false;
      }

      roteiroPassoAtual = roteiro.Dequeue();
      if (iluminacaoModo != roteiroPassoAtual.Modo)
        IluminacaoAlterar(roteiroPassoAtual.Modo);
      _camera.Yaw = roteiroPassoAtual.Yaw;
      _camera.Pitch = roteiroPassoAtual.Pitch;
      cameraDistancia = roteiroPassoAtual.Distancia;
      CameraAtualizar();
      CuboMenorPosicionar(roteiroPassoAtual.OrbitaAngulo);
      return true;
    }

    private void RoteiroCapturar()
    {
      PrintSalvar(Path.Combine(roteiroPasta, roteiroPassoAtual.Arquivo));
    }

    /// Lê o quadro desenhado (antes do SwapBuffers) e grava em PNG.
    private void PrintSalvar(string arquivo)
    {
      int largura = FramebufferSize.X;
      int altura = FramebufferSize.Y;
      byte[] pixels = new byte[largura * altura * 3];
      GL.PixelStore(PixelStoreParameter.PackAlignment, 1);
      GL.ReadPixels(0, 0, largura, altura, PixelFormat.Rgb, PixelType.UnsignedByte, pixels);

      // Em telas Retina o framebuffer tem o dobro do tamanho da janela: reduz pela média de 2x2 pixels.
      while (largura >= 2 * ClientSize.X && altura >= 2 * ClientSize.Y)
        (pixels, largura, altura) = Reduzir(pixels, largura, altura);

      Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(arquivo)));
      File.WriteAllBytes(arquivo, Png(pixels, largura, altura));
      Console.WriteLine("Print salvo em " + arquivo);
    }

    private static (byte[], int, int) Reduzir(byte[] rgb, int largura, int altura)
    {
      int novaLargura = largura / 2;
      int novaAltura = altura / 2;
      byte[] reduzido = new byte[novaLargura * novaAltura * 3];
      for (int y = 0; y < novaAltura; y++)
        for (int x = 0; x < novaLargura; x++)
          for (int c = 0; c < 3; c++)
          {
            int a = ((2 * y) * largura + 2 * x) * 3 + c;
            int b = ((2 * y + 1) * largura + 2 * x) * 3 + c;
            reduzido[(y * novaLargura + x) * 3 + c] = (byte)((rgb[a] + rgb[a + 3] + rgb[b] + rgb[b + 3] + 2) / 4);
          }
      return (reduzido, novaLargura, novaAltura);
    }

    // PNG RGB de 8 bits, sem filtro. O OpenGL devolve as linhas de baixo para cima.
    private static byte[] Png(byte[] rgb, int largura, int altura)
    {
      using var saida = new MemoryStream();
      saida.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);

      byte[] cabecalho = new byte[13];
      BinaryPrimitives.WriteInt32BigEndian(cabecalho.AsSpan(0), largura);
      BinaryPrimitives.WriteInt32BigEndian(cabecalho.AsSpan(4), altura);
      cabecalho[8] = 8;   // bits por canal
      cabecalho[9] = 2;   // tipo de cor: RGB
      PngBloco(saida, "IHDR", cabecalho);

      using var comprimido = new MemoryStream();
      using (var zlib = new ZLibStream(comprimido, CompressionLevel.Fastest, leaveOpen: true))
      {
        int bytesLinha = largura * 3;
        for (int y = altura - 1; y >= 0; y--)
        {
          zlib.WriteByte(0);   // filtro "None"
          zlib.Write(rgb, y * bytesLinha, bytesLinha);
        }
      }
      PngBloco(saida, "IDAT", comprimido.ToArray());
      PngBloco(saida, "IEND", []);
      return saida.ToArray();
    }

    private static void PngBloco(Stream saida, string tipo, byte[] dados)
    {
      byte[] tipoBytes = Encoding.ASCII.GetBytes(tipo);
      byte[] numero = new byte[4];

      BinaryPrimitives.WriteInt32BigEndian(numero, dados.Length);
      saida.Write(numero);
      saida.Write(tipoBytes);
      saida.Write(dados);

      uint crc = Crc32(Crc32(0xFFFFFFFFu, tipoBytes), dados) ^ 0xFFFFFFFFu;
      BinaryPrimitives.WriteUInt32BigEndian(numero, crc);
      saida.Write(numero);
    }

    private static uint Crc32(uint crc, byte[] dados)
    {
      foreach (byte b in dados)
      {
        crc ^= b;
        for (int k = 0; k < 8; k++)
          crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
      }
      return crc;
    }
  }
}
