#version 330 core

// Vertex shader dos cubos, igual ao do LearnOpenTK Chapter2/4-LightingMaps.
// Os atributos vem do VBO montado em Cubo.VerticesDados() / Cubo.VerticesAtributos().
// (Comentarios sem acento: o compilador GLSL do macOS recusa caracteres fora do ASCII.)

layout(location = 0) in vec3 aPosition;
layout(location = 1) in vec3 aNormal;
layout(location = 2) in vec2 aTexCoords;

uniform mat4 model;
uniform mat4 view;
uniform mat4 projection;

out vec3 Normal;
out vec3 FragPos;
out vec2 TexCoords;

void main(void)
{
    gl_Position = vec4(aPosition, 1.0) * model * view * projection;
    // posicao e normal no espaco do mundo (SRU), onde estao as luzes e a camera
    FragPos = vec3(vec4(aPosition, 1.0) * model);
    Normal = aNormal * mat3(transpose(inverse(model)));
    TexCoords = aTexCoords;
}
