using UnityEngine;

namespace EgyptBetweenWorlds.World
{
    public enum WorldWeather { Clear, Overcast, Fog, Rain }

    /// <summary>Lightweight global weather controller for the prototype scene.</summary>
    public sealed class WeatherController : MonoBehaviour
    {
        [SerializeField] private WorldWeather startingWeather = WorldWeather.Clear;
        [SerializeField] private ParticleSystem rainParticles;
        [SerializeField] private Light sun;
        [SerializeField] private Color clearAmbient = new Color(0.55f, 0.58f, 0.62f);
        [SerializeField] private Color overcastAmbient = new Color(0.34f, 0.37f, 0.41f);
        [SerializeField] private Color fogAmbient = new Color(0.43f, 0.45f, 0.47f);
        [SerializeField] private Color rainAmbient = new Color(0.25f, 0.29f, 0.34f);

        public WorldWeather CurrentWeather { get; private set; }

        private void Start() { SetWeather(startingWeather); }

        public void SetWeather(WorldWeather weather)
        {
            CurrentWeather = weather;
            RenderSettings.ambientLight = weather switch
            {
                WorldWeather.Clear => clearAmbient,
                WorldWeather.Overcast => overcastAmbient,
                WorldWeather.Fog => fogAmbient,
                WorldWeather.Rain => rainAmbient,
                _ => clearAmbient
            };

            RenderSettings.fog = weather == WorldWeather.Fog || weather == WorldWeather.Rain;
            RenderSettings.fogDensity = weather == WorldWeather.Fog ? 0.012f :
                                        weather == WorldWeather.Rain ? 0.006f : 0f;

            if (sun != null)
            {
                sun.intensity = weather switch
                {
                    WorldWeather.Clear => 1.1f,
                    WorldWeather.Overcast => 0.65f,
                    WorldWeather.Fog => 0.55f,
                    WorldWeather.Rain => 0.4f,
                    _ => 1f
                };
            }

            if (rainParticles != null)
            {
                if (weather == WorldWeather.Rain && !rainParticles.isPlaying) rainParticles.Play();
                else if (weather != WorldWeather.Rain && rainParticles.isPlaying) rainParticles.Stop();
            }
        }
    }
}
