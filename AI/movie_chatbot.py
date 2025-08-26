import sys
import requests
from deep_translator import GoogleTranslator

API_KEY = "fb065452"
BASE_URL = "http://www.omdbapi.com/"

def translate_text(text):
    return GoogleTranslator(source="en", target="vi").translate(text)

def get_movie_info(title):
    params = {"t": title, "apikey": API_KEY}
    response = requests.get(BASE_URL, params=params)
    data = response.json()
    if data["Response"] == "True":
        plot_vi = translate_text(data['Plot'])
        return f"""
{data['Title']} ({data['Year']})
IMDb: {data['imdbRating']}
Nội dung: {plot_vi}
Diễn viên: {data['Actors']}
        """
    else:
        return "Xin lỗi, mình không tìm thấy phim này."

def search_movies(keyword):
    params = {"s": keyword, "apikey": API_KEY}
    response = requests.get(BASE_URL, params=params)
    data = response.json()
    if data["Response"] == "True":
        results = data.get("Search", [])[:5]
        return "\n".join([f"🎬 {m['Title']} ({m['Year']})" for m in results])
    else:
        return "Không tìm thấy phim nào phù hợp."

if __name__ == "__main__":
    # lấy tham số từ C#
    if len(sys.argv) > 1:
        question = " ".join(sys.argv[1:])
        if "phim" in question.lower():
            print(search_movies(question))
        else:
            print(get_movie_info(question))
    else:
        print("Bạn chưa nhập gì cả.")
