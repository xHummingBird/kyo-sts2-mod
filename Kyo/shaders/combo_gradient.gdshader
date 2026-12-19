shader_type canvas_item;

uniform vec4 top_color : source_color =
    vec4(1.0, 0.902, 0.541, 1.0);

uniform vec4 middle_color : source_color =
    vec4(0.949, 0.541, 0.094, 1.0);

uniform vec4 bottom_color : source_color =
    vec4(0.788, 0.290, 0.039, 1.0);

uniform float gradient_height = 75.0;

varying vec2 local_position;

void vertex()
{
    local_position = VERTEX;
}

void fragment()
{
    float t = clamp(
        local_position.y / gradient_height,
        0.0,
        1.0
    );

    vec3 gradient;

    if (t < 0.5)
    {
        gradient = mix(
            top_color.rgb,
            middle_color.rgb,
            t * 2.0
        );
    }
    else
    {
        gradient = mix(
            middle_color.rgb,
            bottom_color.rgb,
            (t - 0.5) * 2.0
        );
    }

    COLOR = vec4(
        gradient,
        COLOR.a
    );
}