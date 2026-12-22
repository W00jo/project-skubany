SkyboxMaker: Blue core
Free skybox made with SkyboxMaker: https://skyboxmaker.com/

FILES
blue-core_8k.png: 8192 x 4096 panorama (equirectangular 2:1), 8-bit PNG. This is the sky background.
faces/blue-core_px.png to _nz.png: the 6 cube faces, 2048 x 2048, OpenGL convention (+X, -X, +Y, -Y, +Z, -Z).
blue-core_2k.hdr: 2048 x 1024 HDR panorama (Radiance), linear. Use it for scene lighting and reflections.

GODOT 4
On the WorldEnvironment: Environment > Background > Mode = Sky.
Sky > Sky Material = new PanoramaSkyMaterial, then Panorama = blue-core_8k.png.
The PNG is already tonemapped: set Tonemap > Mode to Linear.

UNITY
In the Inspector of blue-core_8k.png: Texture Shape = Cube, Mapping = Latitude-Longitude Layout, Max Size = 8192.
Create a material with the Skybox/Cubemap shader and drop the texture on it.
Window > Rendering > Lighting > Environment > Skybox Material = that material.

UNREAL ENGINE 5
Import blue-core_2k.hdr: Unreal turns it into a TextureCube.
Place an HDRI Backdrop and pick that texture: it lights the scene.
For a sharp background, apply blue-core_8k.png to a sky sphere with an Unlit material.

BLENDER
World > Surface > Color > Environment Texture, then open blue-core_8k.png.
For more accurate lighting, open blue-core_2k.hdr instead.

ROBLOX
Roblox accepts the 2048 px faces.
px > SkyboxRt, nx > SkyboxLf, pz > SkyboxBk, nz > SkyboxFt.
py > SkyboxUp, rotated 90° clockwise.
ny > SkyboxDn, rotated 90° counterclockwise.
Full guide: https://skyboxmaker.com/guides/roblox-skybox

UP TO 16K
Open this skybox in the editor: https://skyboxmaker.com/editor?ciel=coeur-bleu
As long as you don't change it, export goes up to 16K, free and without an account.

LICENSE
Free to use, commercial use included: games, videos, renders, apps.
Crediting SkyboxMaker is not required.
Not allowed: selling or redistributing these files as they are, alone or in an asset pack.
