#version 330 core

// Tecla [0]: sem iluminacao. So a textura, como no LearnOpenTK Chapter1/5-Textures.

struct Material {
    sampler2D diffuse;
    sampler2D specular;
    float     shininess;
};

uniform Material material;

out vec4 FragColor;

in vec2 TexCoords;

void main()
{
    FragColor = texture(material.diffuse, TexCoords);
}
