import axios from "axios";

const baseURL = "http://localhost:5133/api/weather";

const weatherServices = {
    getWeather: async (city) => {
        const response = await axios.get(baseURL, { params: { city } });
        return response.data;
    },
    getCities: async () => {
        const response = await axios.get(`${baseURL}/cities`);
        return response.data;
    },
};

export default weatherServices;