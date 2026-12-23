# Prend des captures d'écran de la plateforme pour le portfolio.
from playwright.sync_api import sync_playwright
import os

URL = "http://localhost:5002"
os.makedirs("captures", exist_ok=True)

with sync_playwright() as p:
    page = p.chromium.launch().new_page(viewport={"width": 1400, "height": 800})
    page.goto(URL + "/")
    page.screenshot(path="captures/accueil.png")

    page.goto(URL + "/Account/Register")
    page.fill("#Name", "Demo")
    page.fill("#Email", "demo@exemple.fr")
    page.fill("#Password", "Demo12345!")
    page.click("button.button")
    page.wait_for_load_state("networkidle")

    videos = [("demo1.mp4", "Présentation de projet", "Vidéo de démonstration."),
              ("demo2.mp4", "Montage vidéo", "Deuxième vidéo de démonstration.")]
    for fichier, titre, texte in videos:
        page.goto(URL + "/Videos/Upload")
        page.screenshot(path="captures/envoi.png")
        page.set_input_files("input[type=file]", fichier)
        page.fill("#Title", titre)
        page.fill("#Description", texte)
        page.click("button.button")
        page.wait_for_url("**/Videos/Details**", timeout=60000)
        page.wait_for_timeout(1500)
    page.screenshot(path="captures/video.png")

    page.goto(URL + "/Videos")
    page.wait_for_timeout(1000)
    page.screenshot(path="captures/mes-videos.png")
