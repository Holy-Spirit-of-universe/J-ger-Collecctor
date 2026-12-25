shader_type spatial;

uniform float speed = 3.0;
uniform float amplitude = 0.08;
uniform float frequency = 6.0;

void vertex() {
    float h = sin(VERTEX.x * frequency + TIME * speed) * amplitude;
    h += sin(VERTEX.z * frequency * 1.3 - TIME * speed * 1.2) * amplitude * 0.6;
    VERTEX.y = h;

    float hx = sin((VERTEX.x + 0.05) * frequency + TIME * speed) * amplitude;
    hx += sin((VERTEX.z + 0.05) * frequency * 1.3 - TIME * speed * 1.2) * amplitude * 0.6;
    NORMAL = normalize(vec3(h - hx, 0.05, 0.0));
}

void fragment() {
    ALBEDO = vec3(0.06, 0.015, 0.01);   // очень тёмный буро-красный
    METALLIC = 0.7;

    // Слабый глянец: на гребнях (там, где NORMAL отклоняется) блики заметнее
    float crest = 1.0 - abs(NORMAL.y);
    ROUGHNESS = mix(0.9, 0.25, crest);  // впадины матовые, гребни чуть глянцевые
    SPECULAR = mix(0.02, 0.25, crest);  // слабый блик только на гребнях
    RIM = 0.0;
}