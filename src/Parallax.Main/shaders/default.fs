#version 330 core
in vec3 color;
out vec4 FragColor;
void main()
{
    // FragColor = vec4(0.7f, 0.7f, 0.7f, 1.0f);
    FragColor = vec4(color, 1.0f);
}