#version 330 core

// Tecla [1]: LearnOpenTK Chapter2/2-BasicLighting (modelo de Phong: ambiente + difusa + especular).
// Unica diferenca: a cor do objeto (objectColor) vem da textura, para a foto continuar no cubo.

struct Material {
    sampler2D diffuse;
    sampler2D specular;
    float     shininess;
};

uniform Material material;
uniform vec3 lightColor;
uniform vec3 lightPos;
uniform vec3 viewPos;

out vec4 FragColor;

in vec3 Normal;
in vec3 FragPos;
in vec2 TexCoords;

void main()
{
    vec3 objectColor = vec3(texture(material.diffuse, TexCoords));

    // ambiente
    float ambientStrength = 0.1;
    vec3 ambient = ambientStrength * lightColor;

    // difusa (Lambert)
    vec3 norm = normalize(Normal);
    vec3 lightDir = normalize(lightPos - FragPos);
    float diff = max(dot(norm, lightDir), 0.0);
    vec3 diffuse = diff * lightColor;

    // especular (Phong)
    float specularStrength = 0.5;
    vec3 viewDir = normalize(viewPos - FragPos);
    vec3 reflectDir = reflect(-lightDir, norm);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), 32);
    vec3 specular = specularStrength * spec * lightColor;

    vec3 result = (ambient + diffuse + specular) * objectColor;
    FragColor = vec4(result, 1.0);
}
