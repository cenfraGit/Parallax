#version 330 core

in vec3 vColor;
in vec3 vNormal;
in vec3 vFragPos;

out vec4 FragColor;

uniform bool uEnableLighting;
uniform vec3 uLightPos;
uniform vec3 uLightCol;
uniform vec3 uCamPos;

void main()
{
    if (!uEnableLighting)
    {
        FragColor = vec4(vColor, 1.0);
        return;
    }

    // pre-calcs
    vec3 N = normalize(vNormal);
    vec3 L = normalize(uLightPos - vFragPos); // light direction

    // ---------------------------------------------------- ambient

    float ambientStrength = 0.2;
    vec3 ambient = ambientStrength * uLightCol;

    // ---------------------------------------------------- diffuse

    float diff = max(dot(N, L), 0.0);
    vec3 diffuse = diff * uLightCol;

    // ---------------------------------------------------- specular

    vec3 R = reflect(-L, N); // direction light bounces off surface
    vec3 V = normalize(uCamPos - vFragPos); // from fragment to cam

    float shininess = 32.0f;
    float specStrength = 0.5f;
    float spec = pow(max(dot(R, V), 0.0), shininess);

    if (dot(N, L) <= 0.0)
        spec = 0.0f;
    vec3 specular = specStrength * spec * uLightCol;

    // ---------------------------------------------------- result

    vec3 result = (ambient + diffuse) * vColor + specular;
    FragColor = vec4(result, 1.0);
}