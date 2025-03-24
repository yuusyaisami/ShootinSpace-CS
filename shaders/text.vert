#version 330 core
layout (location = 0) in vec4 vertex; // (x, y, texX, texY)
out vec2 TexCoords;
uniform mat4 projection;
uniform mat4 model;
uniform mat4 view;

void main()
{
    gl_Position = projection * view * model * vec4(aPos, 1.0);
    TexCoords = vertex.zw;
}
