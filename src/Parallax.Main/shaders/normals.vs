#version 330 core
layout (location = 0) in vec3 aPos;
layout (location = 2) in vec3 aNor;

uniform mat4 uModel;

out vec3 vPos;
out vec3 vNor;

void main()
{
    vPos = vec3(uModel * vec4(aPos, 1.0f));
    vNor = mat3(uModel) * aNor;
    gl_Position = vec4(vPos, 1.0f);
}