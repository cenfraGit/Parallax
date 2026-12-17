#version 330 core
layout (points) in;
layout (line_strip, max_vertices = 2) out;

uniform mat4 uView;
uniform mat4 uProjection;

in vec3 vPos[];
in vec3 vNor[];

void main()
{
    vec3 p = vPos[0];
    vec3 n = normalize(vNor[0]);
    gl_Position = uProjection * uView * vec4(p, 1.0f);
    EmitVertex();
    gl_Position = uProjection * uView * vec4(p + n, 1.0f);
    EmitVertex();
    EndPrimitive();
}