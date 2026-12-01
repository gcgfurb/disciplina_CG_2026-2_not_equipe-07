#version 330 core

// Tecla [3]: LearnOpenTK Chapter2/5-LightCasters-DirectionalLights.
// Luz direcional (ex.: o Sol): so tem direcao, a mesma para todos os fragmentos.
// Correcao em relacao ao original: la o viewDir e normalize(viewPos), sem subtrair a posicao do
// fragmento; aqui e normalize(viewPos - FragPos), como nos demais exemplos.

struct Material {
    sampler2D diffuse;
    sampler2D specular;
    float     shininess;
};

struct Light {
    vec3 direction;

    vec3 ambient;
    vec3 diffuse;
    vec3 specular;
};

uniform Light light;
uniform Material material;
uniform vec3 viewPos;

out vec4 FragColor;

in vec3 Normal;
in vec3 FragPos;
in vec2 TexCoords;

void main()
{
    // ambiente
    vec3 ambient = light.ambient * vec3(texture(material.diffuse, TexCoords));

    // difusa: a direcao da luz e invertida porque a luz "vem de" light.direction
    vec3 norm = normalize(Normal);
    vec3 lightDir = normalize(-light.direction);
    float diff = max(dot(norm, lightDir), 0.0);
    vec3 diffuse = light.diffuse * diff * vec3(texture(material.diffuse, TexCoords));

    // especular
    vec3 viewDir = normalize(viewPos - FragPos);
    vec3 reflectDir = reflect(-lightDir, norm);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), material.shininess);
    vec3 specular = light.specular * spec * vec3(texture(material.specular, TexCoords));

    vec3 result = ambient + diffuse + specular;
    FragColor = vec4(result, 1.0);
}
