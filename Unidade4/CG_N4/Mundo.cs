/*
 As constantes dos pré-processors estão nos arquivos ".csproj"
 desse projeto e da CG_Biblioteca.
*/

using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

//FIXME: padrão Singleton

namespace gcgcg
{
  public partial class Mundo : GameWindow
  {
    private static Objeto mundo = null;

    private char rotuloAtual = '?';
    private Dictionary<char, Objeto> grafoLista = [];
    private Objeto objetoSelecionado = null;

#if CG_Gizmo
    // Eixos maiores que o exemplo (0.5) para aparecerem fora do cubo maior; o eixo Z (azul) é o eixo da órbita.
    private readonly float[] _sruEixos =
    [
       0.0f,  0.0f,  0.0f, /* X- */      3.5f,  0.0f,  0.0f, /* X+ */
       0.0f,  0.0f,  0.0f, /* Y- */      0.0f,  3.5f,  0.0f, /* Y+ */
       0.0f,  0.0f,  0.0f, /* Z- */      0.0f,  0.0f,  3.5f  /* Z+ */
    ];
    private int _vertexBufferObject_sruEixos;
    private int _vertexArrayObject_sruEixos;

    // FPS
    private int frames = 0;
    private Stopwatch stopwatch = new();
#endif

    private Shader _shaderBranca;
    private Shader _shaderVermelha;
    private Shader _shaderVerde;
    private Shader _shaderAzul;
    private Shader _shaderCiano;
    private Shader _shaderMagenta;
    private Shader _shaderAmarela;

    #region Cubos e órbita
    private Cubo _cuboMaior;
    private Cubo _cuboMenor;
    private const double cuboMenorEscala = 0.35;
    private const double cuboMenorRaioOrbita = 2.5;
    private const double orbitaVelocidade = 45.0;   // graus por segundo; positivo = anti-horário
    private bool orbitaAtiva = true;
    #endregion

    #region Texturas
    // Cada textura fica numa unidade de textura própria; os shaders de cada cubo apontam para a sua.
    private Texture _texturaEquipe;      // unidade 0: foto da equipe (cubo maior)
    private Texture _texturaCuboMenor;   // unidade 1: céu estrelado (cubo menor)
    private Texture _texturaEspecular;   // unidade 2: mapa especular (moldura), usado pelos dois cubos
    #endregion

    #region Iluminação
    // Índice = tecla. Os nomes são os dos exemplos do LearnOpenTK (Chapter2) e dos arquivos .frag.
    private static readonly string[] iluminacaoNomes =
    [
      "0-SemIluminacao",
      "2-BasicLighting",
      "4-LightingMaps",
      "5-LightCasters-DirectionalLights",
      "5-LightCasters-PointLights",
      "5-LightCasters-Spotlight",
      "6-MultipleLights"
    ];
    // Um programa por modo para cada cubo: as matrizes e a textura são uniforms do programa,
    // e a Objeto.Desenhar só troca o "model" de cada objeto.
    private Shader[] _shadersCuboMaior;
    private Shader[] _shadersCuboMenor;
    private int iluminacaoModo = 0;
    private readonly List<Ponto> lampadas = [];   // pontos brancos onde estão as luzes pontuais

    // O cubo daqui tem aresta 2 e o do LearnOpenTK, aresta 1: as posições das luzes são as do
    // LearnOpenTK multiplicadas por 2, e a atenuação é a da tabela do LearnOpenGL para alcance 100
    // (o dobro do alcance 50 usado nos exemplos: kl = 0.09 e kq = 0.032).
    private static readonly Vector3 lightPos = new(2.4f, 2.0f, 4.0f);
    private static readonly Vector3[] pointLightPositions =
    [
      new(1.4f, 0.4f, 4.0f),
      new(4.6f, -6.6f, -8.0f),
      new(-8.0f, 4.0f, -24.0f),
      new(0.0f, 0.0f, -6.0f)
    ];
    private static readonly Vector3 dirLightDirection = new(-0.2f, -1.0f, -0.3f);
    private const float atenuacaoConstante = 1.0f;
    private const float atenuacaoLinear = 0.045f;
    private const float atenuacaoQuadratica = 0.0075f;
    #endregion

    #region Câmera sintética
    // A câmera fica numa esfera em volta do centro do cubo maior, sempre olhando para ele.
    // O mouse muda o yaw/pitch (posição na esfera) e a roda do mouse muda o raio (distância).
    private Camera _camera;
    private float cameraDistancia;
    // Vista inicial à direita e acima do cubo: aparecem as faces da frente, da direita e de cima (as
    // iluminadas pela luz principal) e a lâmpada. Yaw -90 seria olhando de frente (do +Z para a origem).
    private const float cameraYawInicial = -120.0f;
    private const float cameraPitchInicial = -25.0f; // negativo = câmera acima, olhando para baixo
    private const float cameraDistanciaInicial = 6.5f;
    private const float cameraDistanciaMinima = 4.0f;    // fora da órbita do cubo menor (raio 2.5 + meio cubo)
    private const float cameraDistanciaMaxima = 20.0f;
    private const float cameraFov = 60.0f;
    private const float mouseSensibilidade = 0.3f;   // graus por pixel arrastado
    #endregion

    public Mundo(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
      : base(gameWindowSettings, nativeWindowSettings)
    {
      mundo ??= new Objeto(null, ref rotuloAtual); //padrão Singleton
    }

    protected override void OnLoad()
    {
      base.OnLoad();

#if CG_DEBUG
      ImprimirVersoesOpenGLShader();
#endif
      Utilitario.Diretivas();
#if CG_DEBUG
      Console.WriteLine("Tamanho interno da janela de desenho: " + FramebufferSize.X + "x" + FramebufferSize.Y);
#endif

      GL.ClearColor(0.1f, 0.1f, 0.1f, 1.0f);

      GL.Enable(EnableCap.DepthTest);       // Ativar teste de profundidade
      GL.Enable(EnableCap.CullFace);        // Descarta as faces de trás (as do Cubo estão em sentido anti-horário vistas de fora)
      // Obs.: GL.Enable(EnableCap.Texture2D) e GL.Enable(EnableCap.Lighting) são do pipeline fixo e não
      // existem no perfil core do OpenGL 3.3+ (dão GL_INVALID_ENUM). Aqui a textura e a luz são
      // calculadas nos shaders, como no LearnOpenTK.

      #region Cores
      _shaderBranca = new Shader("Shaders/shader.vert", "Shaders/shaderBranca.frag");
      _shaderVermelha = new Shader("Shaders/shader.vert", "Shaders/shaderVermelha.frag");
      _shaderVerde = new Shader("Shaders/shader.vert", "Shaders/shaderVerde.frag");
      _shaderAzul = new Shader("Shaders/shader.vert", "Shaders/shaderAzul.frag");
      _shaderCiano = new Shader("Shaders/shader.vert", "Shaders/shaderCiano.frag");
      _shaderMagenta = new Shader("Shaders/shader.vert", "Shaders/shaderMagenta.frag");
      _shaderAmarela = new Shader("Shaders/shader.vert", "Shaders/shaderAmarela.frag");
      #endregion

#if CG_Gizmo
      #region Eixos: SRU
      _vertexBufferObject_sruEixos = GL.GenBuffer();
      GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject_sruEixos);
      GL.BufferData(BufferTarget.ArrayBuffer, _sruEixos.Length * sizeof(float), _sruEixos, BufferUsageHint.StaticDraw);
      _vertexArrayObject_sruEixos = GL.GenVertexArray();
      GL.BindVertexArray(_vertexArrayObject_sruEixos);
      GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
      GL.EnableVertexAttribArray(0);

      stopwatch.Start();
      #endregion
#endif

      #region Texturas
      _texturaEquipe = Texture.LoadFromFile("Imagens/equipe.jpg");
      _texturaCuboMenor = Texture.LoadFromFile("Imagens/ceu_estrelado.jpg");
      _texturaEspecular = Texture.LoadFromFile("Imagens/especular.png");
      #endregion

      #region Shaders de iluminação
      _shadersCuboMaior = new Shader[iluminacaoNomes.Length];
      _shadersCuboMenor = new Shader[iluminacaoNomes.Length];
      for (int i = 0; i < iluminacaoNomes.Length; i++)
      {
        string fragmento = "Shaders/Iluminacao/" + iluminacaoNomes[i] + ".frag";
        _shadersCuboMaior[i] = IluminacaoShaderCriar(fragmento, 0);
        _shadersCuboMenor[i] = IluminacaoShaderCriar(fragmento, 1);
      }
      #endregion

      #region Objeto: cubo maior (fixo na origem do SRU, com a foto da equipe em todas as faces)
      _cuboMaior = new Cubo(mundo, ref rotuloAtual);
      #endregion

      #region Objeto: cubo menor (filho do cubo maior, orbita em volta dele)
      _cuboMenor = new Cubo(_cuboMaior, ref rotuloAtual);
      CuboMenorPosicionar(0.0);
      #endregion

      objetoSelecionado = _cuboMaior;

      _camera = new Camera(Vector3.Zero, FramebufferSize.X / (float)FramebufferSize.Y)
      {
        Fov = cameraFov
      };
      CameraReiniciar();

      IluminacaoAlterar(0);
      Ajuda();
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
      base.OnRenderFrame(e);

      bool roteiroCapturar = RoteiroAplicar();   // só faz algo com "--prints" (ver Captura.cs)

      GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

      _texturaEquipe.Use(TextureUnit.Texture0);
      _texturaCuboMenor.Use(TextureUnit.Texture1);
      _texturaEspecular.Use(TextureUnit.Texture2);

      IluminacaoConfigurar(_shadersCuboMaior[iluminacaoModo]);
      IluminacaoConfigurar(_shadersCuboMenor[iluminacaoModo]);

      mundo.Desenhar(new Transformacao4D(), _camera);

#if CG_Gizmo
      Gizmo_Sru3D();

      frames++;
      if (stopwatch.ElapsedMilliseconds >= 1000)
      {
#if CG_DEBUG
        // Console.WriteLine($"FPS: {frames}");
#endif
        frames = 0;
        stopwatch.Restart();
      }
#endif

      if (printSolicitado)
      {
        printSolicitado = false;
        PrintSalvar(Path.Combine("prints", "print_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png"));
      }
      if (roteiroCapturar)
        RoteiroCapturar();

      SwapBuffers();
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
      base.OnUpdateFrame(e);

      // ☞ 396c2670-8ce0-4aff-86da-0f58cd8dcfdc   TODO: forma otimizada para teclado.
      // TODO: FPS, rotina para calcular o FPS
      // ☞ c9cd577f-826a-4fb2-909a-e6b1fb217b82

      #region Órbita do cubo menor
      // A rotação em Z é pré-multiplicada na matriz do cubo menor (R * T * S), então ele gira em volta
      // do eixo Z do pai (o cubo maior), e não em volta do próprio centro. Ângulo positivo = anti-horário.
      if (orbitaAtiva && !RoteiroAtivo)
        _cuboMenor.MatrizRotacao(orbitaVelocidade * e.Time);
      #endregion

      #region Teclado
      var estadoTeclado = KeyboardState;
      if (estadoTeclado.IsKeyPressed(Keys.Escape))
        Close();
      if (estadoTeclado.IsKeyPressed(Keys.H))
        Ajuda();

      // [0] a [6]: modos de iluminação (teclado normal ou numérico)
      for (int modo = 0; modo < iluminacaoNomes.Length; modo++)
      {
        if (estadoTeclado.IsKeyPressed(Keys.D0 + modo) || estadoTeclado.IsKeyPressed(Keys.KeyPad0 + modo))
          IluminacaoAlterar(modo);
      }

      if (estadoTeclado.IsKeyPressed(Keys.O))
      {
        orbitaAtiva = !orbitaAtiva;
        Console.WriteLine("Órbita do cubo menor: " + (orbitaAtiva ? "ligada" : "pausada"));
      }
      if (estadoTeclado.IsKeyPressed(Keys.R))
        CameraReiniciar();
      if (estadoTeclado.IsKeyPressed(Keys.F12))
        printSolicitado = true;

      // Teclas de apoio do exemplo do professor
      if (estadoTeclado.IsKeyPressed(Keys.Space))
      {
        objetoSelecionado = Grafocena.GrafoCenaProximo(mundo, objetoSelecionado, grafoLista);
        Console.WriteLine("Objeto selecionado: " + objetoSelecionado.Rotulo);
      }
      if (estadoTeclado.IsKeyPressed(Keys.G))
        mundo.GrafocenaImprimir("");
      if (estadoTeclado.IsKeyPressed(Keys.P) && objetoSelecionado != null)
        Console.WriteLine(objetoSelecionado.ToString());
      if (estadoTeclado.IsKeyPressed(Keys.M) && objetoSelecionado != null)
        objetoSelecionado.MatrizImprimir();
      #endregion

      #region Mouse: câmera sintética
      if (MouseState.IsButtonDown(MouseButton.Left))
      {
        Vector2 deslocamento = MouseState.Delta;
        if (deslocamento != Vector2.Zero)
        {
          // arrastar para a direita gira a câmera para a esquerda do cubo (o cubo parece girar para a direita);
          // arrastar para baixo sobe a câmera (aparece mais a face de cima)
          _camera.Yaw += deslocamento.X * mouseSensibilidade;
          _camera.Pitch -= deslocamento.Y * mouseSensibilidade;
          CameraAtualizar();
        }
      }
      if (MouseState.ScrollDelta.Y != 0)
      {
        cameraDistancia = Math.Clamp(cameraDistancia - MouseState.ScrollDelta.Y * 0.5f, cameraDistanciaMinima, cameraDistanciaMaxima);
        CameraAtualizar();
      }
      #endregion

    }

    protected override void OnResize(ResizeEventArgs e)
    {
      base.OnResize(e);

#if CG_DEBUG
      Console.WriteLine("Tamanho interno da janela de desenho: " + FramebufferSize.X + "x" + FramebufferSize.Y);
#endif
      GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
      if (_camera != null && FramebufferSize.Y > 0)
        _camera.AspectRatio = FramebufferSize.X / (float)FramebufferSize.Y;
    }

    protected override void OnUnload()
    {
      mundo.OnUnload();

      GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
      GL.BindVertexArray(0);
      GL.UseProgram(0);

      GL.DeleteBuffer(_vertexBufferObject_sruEixos);
      GL.DeleteVertexArray(_vertexArrayObject_sruEixos);

      GL.DeleteProgram(_shaderBranca.Handle);
      GL.DeleteProgram(_shaderVermelha.Handle);
      GL.DeleteProgram(_shaderVerde.Handle);
      GL.DeleteProgram(_shaderAzul.Handle);
      GL.DeleteProgram(_shaderCiano.Handle);
      GL.DeleteProgram(_shaderMagenta.Handle);
      GL.DeleteProgram(_shaderAmarela.Handle);

      for (int i = 0; i < iluminacaoNomes.Length; i++)
      {
        GL.DeleteProgram(_shadersCuboMaior[i].Handle);
        GL.DeleteProgram(_shadersCuboMenor[i].Handle);
      }

      GL.DeleteTexture(_texturaEquipe.Handle);
      GL.DeleteTexture(_texturaCuboMenor.Handle);
      GL.DeleteTexture(_texturaEspecular.Handle);

      base.OnUnload();
    }

    /// Posiciona o cubo menor na órbita: matriz = Rz(angulo) * T(raio, 0, 0) * S(escala), relativa ao cubo maior.
    private void CuboMenorPosicionar(double angulo)
    {
      _cuboMenor.MatrizAtribuirIdentidade();
      _cuboMenor.MatrizEscalaXYZ(cuboMenorEscala, cuboMenorEscala, cuboMenorEscala);
      _cuboMenor.MatrizTranslacaoXYZ(cuboMenorRaioOrbita, 0, 0);
      if (angulo != 0.0)
        _cuboMenor.MatrizRotacao(angulo);
    }

    #region Câmera sintética

    private void CameraReiniciar()
    {
      _camera.Yaw = cameraYawInicial;
      _camera.Pitch = cameraPitchInicial;
      cameraDistancia = cameraDistanciaInicial;
      CameraAtualizar();
    }

    /// Coloca a câmera a "cameraDistancia" do centro do cubo maior, na direção oposta à que ela olha
    /// (Front, calculado pela Camera a partir do yaw/pitch). Assim ela sempre olha para o centro do cubo.
    private void CameraAtualizar()
    {
      Ponto4D centro = _cuboMaior.Bbox().ObterCentro;
      Vector3 alvo = new((float)centro.X, (float)centro.Y, (float)centro.Z);
      _camera.Position = alvo - _camera.Front * cameraDistancia;
    }

    #endregion

    #region Iluminação

    private static Shader IluminacaoShaderCriar(string fragmento, int unidadeTexturaDifusa)
    {
      var shader = new Shader("Shaders/Iluminacao/iluminacao.vert", fragmento);
      shader.SetInt("material.diffuse", unidadeTexturaDifusa);
      shader.SetInt("material.specular", 2);
      shader.SetFloat("material.shininess", 32.0f);
      return shader;
    }

    private void IluminacaoAlterar(int modo)
    {
      iluminacaoModo = modo;
      _cuboMaior.ShaderObjeto = _shadersCuboMaior[modo];
      _cuboMenor.ShaderObjeto = _shadersCuboMenor[modo];

      // Lâmpadas: pontos brancos onde estão as luzes com posição (o LearnOpenTK desenha um cubo branco
      // no lugar). Só recria quando o conjunto de luzes muda (os modos 1, 2 e 4 usam a mesma luz).
      Vector3[] posicoes = modo switch
      {
        1 or 2 or 4 => [lightPos],
        6 => pointLightPositions,
        _ => []
      };
      if (!LampadasIguais(posicoes))
      {
        foreach (var lampada in lampadas)
        {
          if (objetoSelecionado == lampada)
            objetoSelecionado = _cuboMaior;
          lampada.ObjetoRemover();
        }
        lampadas.Clear();
        foreach (var posicao in posicoes)
          LampadaAdicionar(posicao);
      }

      Title = "CG_N4 | iluminação [" + modo + "] " + iluminacaoNomes[modo];
      Console.WriteLine("Iluminação [" + modo + "]: " + iluminacaoNomes[modo]);
    }

    private void LampadaAdicionar(Vector3 posicao)
    {
      var lampada = new Ponto(mundo, ref rotuloAtual, new Ponto4D(posicao.X, posicao.Y, posicao.Z))
      {
        PrimitivaTamanho = 16,
        ShaderObjeto = _shaderBranca
      };
      lampadas.Add(lampada);
    }

    private bool LampadasIguais(Vector3[] posicoes)
    {
      if (posicoes.Length != lampadas.Count)
        return false;
      for (int i = 0; i < posicoes.Length; i++)
      {
        Ponto4D ponto = lampadas[i].PontosId(0);
        if (ponto.X != posicoes[i].X || ponto.Y != posicoes[i].Y || ponto.Z != posicoes[i].Z)
          return false;
      }
      return true;
    }

    /// Uniforms das luzes, com os mesmos valores dos exemplos do LearnOpenTK (Chapter2).
    private void IluminacaoConfigurar(Shader shader)
    {
      shader.SetVector3("viewPos", _camera.Position);

      switch (iluminacaoModo)
      {
        case 1: // 2-BasicLighting
          shader.SetVector3("lightColor", new Vector3(1.0f, 1.0f, 1.0f));
          shader.SetVector3("lightPos", lightPos);
          break;

        case 2: // 4-LightingMaps
          shader.SetVector3("light.position", lightPos);
          shader.SetVector3("light.ambient", new Vector3(0.2f));
          shader.SetVector3("light.diffuse", new Vector3(0.5f));
          shader.SetVector3("light.specular", new Vector3(1.0f));
          break;

        case 3: // 5-LightCasters-DirectionalLights
          shader.SetVector3("light.direction", dirLightDirection);
          shader.SetVector3("light.ambient", new Vector3(0.2f));
          shader.SetVector3("light.diffuse", new Vector3(0.5f));
          shader.SetVector3("light.specular", new Vector3(1.0f));
          break;

        case 4: // 5-LightCasters-PointLights
          shader.SetVector3("light.position", lightPos);
          shader.SetFloat("light.constant", atenuacaoConstante);
          shader.SetFloat("light.linear", atenuacaoLinear);
          shader.SetFloat("light.quadratic", atenuacaoQuadratica);
          shader.SetVector3("light.ambient", new Vector3(0.2f));
          shader.SetVector3("light.diffuse", new Vector3(0.5f));
          shader.SetVector3("light.specular", new Vector3(1.0f));
          break;

        case 5: // 5-LightCasters-Spotlight: lanterna na câmera
          shader.SetVector3("light.position", _camera.Position);
          shader.SetVector3("light.direction", _camera.Front);
          shader.SetFloat("light.cutOff", MathF.Cos(MathHelper.DegreesToRadians(12.5f)));
          shader.SetFloat("light.outerCutOff", MathF.Cos(MathHelper.DegreesToRadians(17.5f)));
          shader.SetFloat("light.constant", atenuacaoConstante);
          shader.SetFloat("light.linear", atenuacaoLinear);
          shader.SetFloat("light.quadratic", atenuacaoQuadratica);
          shader.SetVector3("light.ambient", new Vector3(0.2f));
          shader.SetVector3("light.diffuse", new Vector3(0.5f));
          shader.SetVector3("light.specular", new Vector3(1.0f));
          break;

        case 6: // 6-MultipleLights
          shader.SetVector3("dirLight.direction", dirLightDirection);
          shader.SetVector3("dirLight.ambient", new Vector3(0.05f, 0.05f, 0.05f));
          shader.SetVector3("dirLight.diffuse", new Vector3(0.4f, 0.4f, 0.4f));
          shader.SetVector3("dirLight.specular", new Vector3(0.5f, 0.5f, 0.5f));

          for (int i = 0; i < pointLightPositions.Length; i++)
          {
            shader.SetVector3($"pointLights[{i}].position", pointLightPositions[i]);
            shader.SetVector3($"pointLights[{i}].ambient", new Vector3(0.05f, 0.05f, 0.05f));
            shader.SetVector3($"pointLights[{i}].diffuse", new Vector3(0.8f, 0.8f, 0.8f));
            shader.SetVector3($"pointLights[{i}].specular", new Vector3(1.0f, 1.0f, 1.0f));
            shader.SetFloat($"pointLights[{i}].constant", atenuacaoConstante);
            shader.SetFloat($"pointLights[{i}].linear", atenuacaoLinear);
            shader.SetFloat($"pointLights[{i}].quadratic", atenuacaoQuadratica);
          }

          shader.SetVector3("spotLight.position", _camera.Position);
          shader.SetVector3("spotLight.direction", _camera.Front);
          shader.SetVector3("spotLight.ambient", new Vector3(0.0f, 0.0f, 0.0f));
          shader.SetVector3("spotLight.diffuse", new Vector3(1.0f, 1.0f, 1.0f));
          shader.SetVector3("spotLight.specular", new Vector3(1.0f, 1.0f, 1.0f));
          shader.SetFloat("spotLight.constant", atenuacaoConstante);
          shader.SetFloat("spotLight.linear", atenuacaoLinear);
          shader.SetFloat("spotLight.quadratic", atenuacaoQuadratica);
          shader.SetFloat("spotLight.cutOff", MathF.Cos(MathHelper.DegreesToRadians(12.5f)));
          shader.SetFloat("spotLight.outerCutOff", MathF.Cos(MathHelper.DegreesToRadians(17.5f)));
          break;
      }
    }

    #endregion

    private static void Ajuda()
    {
      Console.WriteLine("__ Teclas e mouse: _______________");
      Console.WriteLine(" [0]     sem iluminação");
      Console.WriteLine(" [1]     2-BasicLighting");
      Console.WriteLine(" [2]     4-LightingMaps");
      Console.WriteLine(" [3]     5-LightCasters-DirectionalLights");
      Console.WriteLine(" [4]     5-LightCasters-PointLights");
      Console.WriteLine(" [5]     5-LightCasters-Spotlight");
      Console.WriteLine(" [6]     6-MultipleLights");
      Console.WriteLine(" mouse   arrastar com o botão esquerdo: gira a câmera em volta do cubo maior");
      Console.WriteLine(" roda    aproxima / afasta a câmera");
      Console.WriteLine(" [R]     volta a câmera para a posição inicial");
      Console.WriteLine(" [O]     pausa / continua a órbita do cubo menor");
      Console.WriteLine(" [F12]   salva um print em prints/");
      Console.WriteLine(" [Espaço] seleciona o próximo objeto do grafo de cena; [G] grafo; [P] dados; [M] matriz");
      Console.WriteLine(" [H]     esta ajuda; [Esc] sair");
      Console.WriteLine("__________________________________ \n");
    }

    private static void ImprimirVersoesOpenGLShader()
    {
#if CG_OpenGL && !CG_DirectX
      Console.WriteLine("__ Versões OpenGL/Shader: _______");
      Console.WriteLine("OpenGL: " + GL.GetString(StringName.Version));
      Console.WriteLine("GLSL: " + GL.GetString(StringName.ShadingLanguageVersion));
      Console.WriteLine("Vertex Shader: " + LerVersaoShader("Shaders/shader.vert"));
      Console.WriteLine("Fragment Shader: " + LerVersaoShader("Shaders/shaderBranca.frag"));
      Console.WriteLine("__________________________________ \n");
#endif
    }

    private static string LerVersaoShader(string caminhoShader)
    {
      if (!File.Exists(caminhoShader))
        return "arquivo não encontrado: " + caminhoShader;

      foreach (string linha in File.ReadLines(caminhoShader))
      {
        string linhaTratada = linha.Trim();
        if (linhaTratada.StartsWith("#version", StringComparison.Ordinal))
          return linhaTratada;
      }

      return "sem diretiva #version em " + caminhoShader;
    }

#if CG_Gizmo
    private void Gizmo_Sru3D()
    {
#if CG_OpenGL && !CG_DirectX
      var model = Matrix4.Identity;
      GL.BindVertexArray(_vertexArrayObject_sruEixos);
      // EixoX
      _shaderVermelha.SetMatrix4("model", model);
      _shaderVermelha.SetMatrix4("view", _camera.GetViewMatrix());
      _shaderVermelha.SetMatrix4("projection", _camera.GetProjectionMatrix());
      _shaderVermelha.Use();
      GL.DrawArrays(PrimitiveType.Lines, 0, 2);
      // EixoY
      _shaderVerde.SetMatrix4("model", model);
      _shaderVerde.SetMatrix4("view", _camera.GetViewMatrix());
      _shaderVerde.SetMatrix4("projection", _camera.GetProjectionMatrix());
      _shaderVerde.Use();
      GL.DrawArrays(PrimitiveType.Lines, 2, 2);
      // EixoZ
      _shaderAzul.SetMatrix4("model", model);
      _shaderAzul.SetMatrix4("view", _camera.GetViewMatrix());
      _shaderAzul.SetMatrix4("projection", _camera.GetProjectionMatrix());
      _shaderAzul.Use();
      GL.DrawArrays(PrimitiveType.Lines, 4, 2);
#elif CG_DirectX && !CG_OpenGL
      Console.WriteLine(" .. Coloque aqui o seu código em DirectX");
#elif (CG_DirectX && CG_OpenGL) || (!CG_DirectX && !CG_OpenGL)
      Console.WriteLine(" .. ERRO de Render - escolha OpenGL ou DirectX !!");
#endif
    }
#endif

  }
}
