# -*- coding: utf-8 -*-
"""MyPrograms: MPEI/myprograms-mpei.xmp2 -> packaging/template.xml (MpeIndex-Schema)."""
import os
import xml.etree.ElementTree as ET

ROOT = r"C:\OpenCode\MyPrograms"
SRC = os.path.join(ROOT, "MPEI", "myprograms-mpei.xmp2")
OUT = os.path.join(ROOT, "packaging", "template.xml")
os.makedirs(os.path.dirname(OUT), exist_ok=True)

tree = ET.parse(SRC)
root = tree.getroot()
print("Kinder:", [c.tag for c in root])
for tag in ("ProjectSettings", "PluginDependencies", "IsSkin", "UniqueFileList"):
    el = root.find(tag)
    if el is not None:
        root.remove(el)

ver = root.find("GeneralInfo/Version")
for k, v in zip(("Major", "Minor", "Build", "Revision"), (1, 0, 2, 0)):
    e = ver.find(k)
    if e is None:
        e = ET.SubElement(ver, k)
    e.text = str(v)

v = root.find("Version")
if v is not None:
    v.text = "2.0"

for dep in root.findall("./Dependencies/Items/DependencyItem"):
    typ = (dep.findtext("Type") or "").strip()
    if typ == "MediaPortal":
        mv = dep.find("MinVersion")
        for k, val in zip(("Major", "Minor", "Build", "Revision"), (1, 4, 0, 0)):
            mv.find(k).text = str(val)
        xv = dep.find("MaxVersion")
        for k in ("Major", "Minor", "Build", "Revision"):
            xv.find(k).text = "*"
        dep.find("WarnOnly").text = "true"
        dep.find("Message").text = ("Targets MediaPortal 1.39 (x86 and x64). Other MP1 "
                                    "releases are unverified.")

# Skin-Eintraege fuer alte Skins (default/defaultWide) entfernen
dropped = 0
for parent in root.iter("Items"):
    for fi in list(parent):
        if fi.tag == "FileItem":
            dest = (fi.findtext("DestinationFilename") or "").lower()
            if dest.endswith("\\default\\myprograms.xml") or dest.endswith("\\default\\dialogfileinfo.xml") \
                    or dest.endswith("\\defaultwide\\myprograms.xml") or dest.endswith("\\defaultwide\\dialogfileinfo.xml") \
                    or "\\default\\media\\" in dest or "\\defaultwide\\media\\" in dest:
                print("entfernt (Skin):", fi.findtext("DestinationFilename"))
                parent.remove(fi)
                dropped += 1

changed = 0
for el in root.iter("LocalFileName"):
    t = (el.text or "")
    new = t.replace("..\\bin\\Release\\GUIPrograms.dll", "..\\bin\\x64\\GUIPrograms.dll")
    if "GUIPrograms.dll" not in new and not new.startswith("..\\GUIPrograms.Base"):
        new = "..\\GUIPrograms.Base\\" + os.path.basename(new)
    if new != el.text:
        el.text = new
        changed += 1
print("entfernt:", dropped, "| LocalFileName geaendert:", changed)

# leere Skin-Gruppen entfernen
groups_items = root.find("Groups/Items")
if groups_items is not None:
    for g in list(groups_items):
        if not g.findall("Files/Items/FileItem"):
            print("Gruppe entfernt (leer):", g.get("Name"))
            groups_items.remove(g)
# Icon-/Wizard-Bild-Parameter leeren (Dateien zeigen auf alte Skin-Grafik)
for sp in root.iter("SectionParam"):
    if (sp.findtext("ValueType") or "") == "File" or sp.get("Name") in ("Icon", "Online Icon"):
        v = sp.find("Value")
        if v is not None:
            v.text = ""

ET.ElementTree(root).write(OUT, encoding="utf-8", xml_declaration=True)
print("geschrieben:", OUT)
for el in sorted({e.text for e in root.iter("LocalFileName") if e.text}):
    p = os.path.normpath(os.path.join(os.path.dirname(OUT), el.replace("\\", os.sep)))
    print("  ", "OK " if os.path.exists(p) else "FEHLT", el)
