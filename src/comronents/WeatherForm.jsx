import { useState, useEffect } from "react";
import weatherServices from "../setvices/weatherServices";
import "./WeatherForm.css";

function WeatherForm() {
    const [city, setCity] = useState("");
    const [weather, setWeather] = useState(null);
    const [error, setError] = useState("");
    const [loading, setLoading] = useState(false);
    const [showList, setShowList] = useState(false);
    const [cities, setCities] = useState([]);

    useEffect(() => {
        weatherServices
            .getCities()
            .then((data) => setCities(data))
            .catch((err) => console.error("Error loading cities - ", err));
    }, []);

    const searchCity = async (name) => {
        if (!name.trim()) {
            setError("Введіть назву міста");
            setWeather(null);
            return;
        }

        setLoading(true);
        setError("");
        setWeather(null);

        try {
            const data = await weatherServices.getWeather(name.trim());
            setWeather(data);
        } catch (err) {
            if (err.response?.status === 404) {
                setError("Місто не знайдено");
            } else {
                setError("Не вдалося отримати погоду. Спробуйте пізніше");
            }
            console.error("Error - ", err);
        } finally {
            setLoading(false);
        }
    };

    const handlerSubmit = (event) => {
        event.preventDefault();
        searchCity(city);
    };

    const handleCityClick = (name) => {
        setCity(name);
        setShowList(false);
        searchCity(name);
    };

    return (
        <div className="weather-container">
            <h2>Погода</h2>

            <form className="weather-form" onSubmit={handlerSubmit}>
                <input
                    id="weatherCity"
                    className="weather-input"
                    value={city}
                    onChange={(e) => setCity(e.target.value)}
                    type="text"
                    placeholder="Введіть місто"
                />
                <button className="weather-button" type="submit" disabled={loading}>
                    {loading ? "Пошук..." : "Пошук"}
                </button>
                <button
                    className="weather-button"
                    type="button"
                    onClick={() => setShowList((prev) => !prev)}
                >
                    Список міст
                </button>
            </form>

            {error && <p className="weather-error">{error}</p>}

            {showList && (
                <ul className="weather-cities">
                    {cities.map((c) => (
                        <li key={c.city}>
                            <button
                                type="button"
                                className="weather-city-item"
                                onClick={() => handleCityClick(c.city)}
                            >
                                {c.city}
                            </button>
                        </li>
                    ))}
                </ul>
            )}

            {weather && (
                <div className="weather-card">
                    <h3>{weather.city}</h3>
                    <p className="weather-temp">{weather.temperature}°C</p>
                    <p className="weather-desc">{weather.description}</p>
                    <div className="weather-details">
                        <span>Вологість: {weather.humidity}%</span>
                        <span>Вітер: {weather.windSpeed} м/с</span>
                    </div>
                </div>
            )}
        </div>
    );
}

export default WeatherForm;
