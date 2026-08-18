// See https://aka.ms/new-console-template for more information
using Silk.NET.SDL;
using Silk.NET.Maths;
using SampleApp;

const int _up = 1073741906;
const int _down = 1073741905;
const int _left = 1073741904;
const int _right = 1073741903;

Silk.NET.Maths.Rectangle<int> rect = new Rectangle<int>(100, 100, 200, 200);

int c = 255;
const int arrowKeyUpper = 1073741906;
const int arrowKeyLower = 1073741905;
const int arrowKeyRight = 1073741903;
const int arrowKeyLeft = 1073741904;

var sdl = Sdl.GetApi();
if (sdl.Init(Sdl.InitVideo) != 0)
{
    Console.WriteLine($"SDL failed: {sdl.GetErrorS()}");
    return;
}
unsafe
{
    // Create a window
    var window = sdl.CreateWindow(
        "Hello SDL",
        Sdl.WindowposCentered,
        Sdl.WindowposCentered,
        800,
        600,
        (uint)WindowFlags.Shown);
    if (window == null)
    {
        Console.WriteLine($"Window failed: {sdl.GetErrorS()}");
        return;
    }
    var renderer = sdl.CreateRenderer(
            window,
            -1,
            (uint)RendererFlags.Accelerated
        );

    bool running = true;

    while (running)
    {
        Event e;        
        while (sdl.PollEvent(&e) != 0)
        {
            if (e.Type == (uint)EventType.Quit)
            {
                running = false;
            }
            if ((EventType)e.Type == EventType.Keydown)
            {
                var keyNum = e.Key.Keysym.Sym;

                switch (keyNum)
                {
                    case arrowKeyLeft:
                        rect.Origin.X -= 5;
                        break;
                    case arrowKeyRight:
                        rect.Origin.X += 5;
                        break;
                    case arrowKeyUpper:
                        rect.Origin.Y -= 5;
                        break;
                    case arrowKeyLower:
                        rect.Origin.Y += 5;
                        break;
                    default:
                        Console.WriteLine(keyNum);
                        c = keyNum % 255;
                        break;
                }


            }
        }
        sdl.SetRenderDrawColor(
            renderer,
            (byte)0,
            (byte)0,
            (byte)0,
            (byte)255);
        sdl.RenderClear(renderer);
        sdl.SetRenderDrawColor(
                renderer,
                (byte)((int)c * 0.5),
                (byte)((int)c % 4 * 29),
                (byte)((int)c % 10 * 17),
                (byte)255
            );
        sdl.RenderFillRect(
                renderer,
                in rect
            );

        // Show frame
        sdl.RenderPresent(renderer);
    }
    sdl.DestroyRenderer(renderer);
    sdl.DestroyWindow(window);
}
sdl.Quit();