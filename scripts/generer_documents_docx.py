import os
import re
import docx
from docx.shared import Inches, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_ALIGN_VERTICAL
from docx.oxml import OxmlElement, parse_xml
from docx.oxml.ns import nsdecls, qn

def set_cell_background(cell, fill_hex):
    tcPr = cell._tc.get_or_add_tcPr()
    shd = parse_xml(f'<w:shd {nsdecls("w")} w:fill="{fill_hex}"/>')
    tcPr.append(shd)

def set_cell_margins(cell, top=100, bottom=100, left=150, right=150):
    tcPr = cell._tc.get_or_add_tcPr()
    tcMar = parse_xml(f'<w:tcMar {nsdecls("w")}><w:top w:w="{top}" w:type="dxa"/><w:bottom w:w="{bottom}" w:type="dxa"/><w:left w:w="{left}" w:type="dxa"/><w:right w:w="{right}" w:type="dxa"/></w:tcMar>')
    tcPr.append(tcMar)

def add_footer_and_header(doc, doc_title):
    section = doc.sections[0]
    section.top_margin = Inches(1)
    section.bottom_margin = Inches(1)
    section.left_margin = Inches(1)
    section.right_margin = Inches(1)
    
    # Header
    header = section.header
    hp = header.paragraphs[0]
    hp.alignment = WD_ALIGN_PARAGRAPH.RIGHT
    hrun = hp.add_run(f"Ville de Trois-Rivières — {doc_title}")
    hrun.font.name = 'Calibri'
    hrun.font.size = Pt(8.5)
    hrun.font.color.rgb = RGBColor(120, 120, 120)
    
    # Footer
    footer = section.footer
    fp = footer.paragraphs[0]
    fp.alignment = WD_ALIGN_PARAGRAPH.CENTER
    frun = fp.add_run("Génie Logiciel / Projet d'Intégration I (A2026) — Équipe TriNova V3R : E. Amedjiko, K. L. Bombo, É. R. Ntefack, J. Beausoleil | Décembre 2026")
    frun.font.name = 'Calibri'
    frun.font.size = Pt(8.5)
    frun.font.color.rgb = RGBColor(120, 120, 120)

def safe_save_doc(doc, target_path):
    try:
        doc.save(target_path)
        print(f"Enregistre avec succes : {target_path}")
        return target_path
    except PermissionError:
        base, ext = os.path.splitext(target_path)
        alt1 = f"{base}_MisAJour{ext}"
        try:
            doc.save(alt1)
            print(f"Fichier cible verrouille (ouvert dans Word). Enregistre sous : {alt1}")
            return alt1
        except PermissionError:
            import time
            alt2 = f"{base}_Final_{int(time.time())}{ext}"
            doc.save(alt2)
            print(f"Fichier verrouille. Enregistre sous : {alt2}")
            return alt2

def convert_md_to_docx(md_path, docx_path, doc_title):
    with open(md_path, 'r', encoding='utf-8') as f:
        content = f.read()

    doc = docx.Document()
    add_footer_and_header(doc, doc_title)

    lines = content.split('\n')
    in_table = False
    table_rows = []
    in_code = False
    code_lines = []

    i = 0
    while i < len(lines):
        line = lines[i]

        # Code block
        if line.strip().startswith('```'):
            if in_code:
                in_code = False
                p = doc.add_paragraph()
                p.paragraph_format.left_indent = Inches(0.4)
                p.paragraph_format.space_before = Pt(4)
                p.paragraph_format.space_after = Pt(6)
                run = p.add_run('\n'.join(code_lines))
                run.font.name = 'Consolas'
                run.font.size = Pt(9)
                run.font.color.rgb = RGBColor(30, 41, 59)
                code_lines = []
            else:
                in_code = True
                code_lines = []
            i += 1
            continue

        if in_code:
            code_lines.append(line)
            i += 1
            continue

        # Table detection
        if line.strip().startswith('|') and line.strip().endswith('|'):
            table_rows.append(line)
            in_table = True
            i += 1
            continue
        elif in_table:
            # End of table, process it
            in_table = False
            process_table(doc, table_rows)
            table_rows = []

        # Empty lines
        if not line.strip():
            i += 1
            continue

        # Headings
        if line.startswith('# '):
            p = doc.add_paragraph()
            p.paragraph_format.space_before = Pt(16)
            p.paragraph_format.space_after = Pt(8)
            run = p.add_run(line[2:].strip())
            run.font.name = 'Calibri'
            run.font.size = Pt(20)
            run.font.bold = True
            run.font.color.rgb = RGBColor(26, 54, 93) # Navy
        elif line.startswith('## '):
            p = doc.add_paragraph()
            p.paragraph_format.space_before = Pt(14)
            p.paragraph_format.space_after = Pt(6)
            run = p.add_run(line[3:].strip())
            run.font.name = 'Calibri'
            run.font.size = Pt(15)
            run.font.bold = True
            run.font.color.rgb = RGBColor(43, 108, 176) # Blue
        elif line.startswith('### '):
            p = doc.add_paragraph()
            p.paragraph_format.space_before = Pt(10)
            p.paragraph_format.space_after = Pt(4)
            run = p.add_run(line[4:].strip())
            run.font.name = 'Calibri'
            run.font.size = Pt(12.5)
            run.font.bold = True
            run.font.color.rgb = RGBColor(45, 55, 72)
        elif line.startswith('#### '):
            p = doc.add_paragraph()
            p.paragraph_format.space_before = Pt(8)
            p.paragraph_format.space_after = Pt(3)
            run = p.add_run(line[5:].strip())
            run.font.name = 'Calibri'
            run.font.size = Pt(11)
            run.font.bold = True
            run.font.color.rgb = RGBColor(74, 85, 104)
        elif line.strip().startswith('---'):
            # Horizontal rule
            p = doc.add_paragraph()
            p.paragraph_format.space_before = Pt(6)
            p.paragraph_format.space_after = Pt(6)
            run = p.add_run('_______________________________________________________________________________')
            run.font.size = Pt(8)
            run.font.color.rgb = RGBColor(200, 200, 200)
        # Image markdown: ![caption](path)
        elif re.match(r'!\[(.*?)\]\((.*?)\)', line.strip()):
            img_match = re.match(r'!\[(.*?)\]\((.*?)\)', line.strip())
            caption = img_match.group(1)
            img_rel = img_match.group(2)
            md_dir = os.path.dirname(md_path)
            img_full = os.path.normpath(os.path.join(md_dir, img_rel))
            if os.path.exists(img_full):
                try:
                    p_img = doc.add_paragraph()
                    p_img.alignment = WD_ALIGN_PARAGRAPH.CENTER
                    p_img.paragraph_format.space_before = Pt(10)
                    p_img.paragraph_format.space_after = Pt(2)
                    run_img = p_img.add_run()
                    run_img.add_picture(img_full, width=Inches(6.2))

                    if caption:
                        p_cap = doc.add_paragraph()
                        p_cap.alignment = WD_ALIGN_PARAGRAPH.CENTER
                        p_cap.paragraph_format.space_before = Pt(2)
                        p_cap.paragraph_format.space_after = Pt(10)
                        run_cap = p_cap.add_run(f"Figure : {caption}")
                        run_cap.font.name = 'Calibri'
                        run_cap.font.size = Pt(8.5)
                        run_cap.font.italic = True
                        run_cap.font.color.rgb = RGBColor(100, 116, 139)
                except Exception as e:
                    print(f"Erreur insertion image {img_full}: {e}")
            i += 1
            continue

        elif line.strip().startswith('* ') or line.strip().startswith('- '):
            p = doc.add_paragraph(style='List Bullet')
            p.paragraph_format.space_after = Pt(3)
            add_formatted_runs(p, line.strip()[2:])
        elif re.match(r'^\d+\.\s', line.strip()):
            p = doc.add_paragraph(style='List Number')
            p.paragraph_format.space_after = Pt(3)
            sub_text = re.sub(r'^\d+\.\s', '', line.strip())
            add_formatted_runs(p, sub_text)
        elif line.strip().startswith('>'):
            # Blockquote
            p = doc.add_paragraph()
            p.paragraph_format.left_indent = Inches(0.4)
            p.paragraph_format.space_before = Pt(4)
            p.paragraph_format.space_after = Pt(4)
            run = p.add_run("“ " + line.strip()[1:].strip())
            run.font.italic = True
            run.font.color.rgb = RGBColor(90, 90, 90)
        else:
            p = doc.add_paragraph()
            p.paragraph_format.space_after = Pt(4)
            add_formatted_runs(p, line.strip())

        i += 1

    if in_table and table_rows:
        process_table(doc, table_rows)

    saved_path = safe_save_doc(doc, docx_path)
    return saved_path

def add_formatted_runs(paragraph, text):
    # Regex parser for bold (**text**), italics (*text*), code (`text`)
    parts = re.split(r'(\*\*.*?\*\*|\*.*?\*|`.*?`)', text)
    for part in parts:
        if not part:
            continue
        if part.startswith('**') and part.endswith('**'):
            run = paragraph.add_run(part[2:-2])
            run.bold = True
        elif part.startswith('*') and part.endswith('*'):
            run = paragraph.add_run(part[1:-1])
            run.italic = True
        elif part.startswith('`') and part.endswith('`'):
            run = paragraph.add_run(part[1:-1])
            run.font.name = 'Consolas'
            run.font.size = Pt(9.5)
            run.font.color.rgb = RGBColor(180, 40, 40)
        else:
            paragraph.add_run(part)

def process_table(doc, rows):
    parsed = []
    for r in rows:
        cells = [c.strip() for c in r.split('|')[1:-1]]
        if all(re.match(r'^:?-+:?$', c) for c in cells):
            continue # separator line
        parsed.append(cells)

    if not parsed:
        return

    col_count = max(len(row) for row in parsed)
    table = doc.add_table(rows=len(parsed), cols=col_count)
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.autofit = True

    for r_idx, row in enumerate(parsed):
        is_header = (r_idx == 0)
        trPr = table.rows[r_idx]._tr.get_or_add_trPr()
        trPr.append(parse_xml(f'<w:cantSplit {nsdecls("w")}/>'))
        if is_header:
            trPr.append(parse_xml(f'<w:tblHeader {nsdecls("w")}/>'))
        for c_idx in range(col_count):
            val = row[c_idx] if c_idx < len(row) else ""
            cell = table.cell(r_idx, c_idx)
            cell.text = ""
            p = cell.paragraphs[0]
            p.paragraph_format.space_after = Pt(2)
            p.paragraph_format.space_before = Pt(2)

            if is_header:
                set_cell_background(cell, "1A365D") # Navy blue
                run = p.add_run(val)
                run.bold = True
                run.font.name = 'Calibri'
                run.font.size = Pt(9.5)
                run.font.color.rgb = RGBColor(255, 255, 255)
            else:
                if r_idx % 2 == 1:
                    set_cell_background(cell, "F7FAFC")
                else:
                    set_cell_background(cell, "FFFFFF")
                add_formatted_runs(p, val)
                for r in p.runs:
                    r.font.name = 'Calibri'
                    r.font.size = Pt(9)

            set_cell_margins(cell, top=100, bottom=100, left=150, right=150)

    p_after = doc.add_paragraph()
    p_after.paragraph_format.space_before = Pt(4)
    p_after.paragraph_format.space_after = Pt(4)

if __name__ == '__main__':
    doc1_md = 'Livrables_Remise/02_Document_Genie_Logiciel/Document_1_Genie_Logiciel_Et_Gestion_Scrum.md'
    doc1_docx = 'Livrables_Remise/02_Document_Genie_Logiciel/Document_1_Genie_Logiciel_Et_Gestion_Scrum.docx'
    p1 = convert_md_to_docx(doc1_md, doc1_docx, "Rapport de Génie Logiciel & Scrum")
    print("Document 1 généré dans :", p1)

    doc2_md = 'Livrables_Remise/03_Document_Visuels_Et_Guide/Document_2_Visuels_Bugs_Et_Guide_Utilisateur.md'
    doc2_docx = 'Livrables_Remise/03_Document_Visuels_Et_Guide/Document_2_Visuels_Bugs_Et_Guide_Utilisateur.docx'
    p2 = convert_md_to_docx(doc2_md, doc2_docx, "Visuels, Bugs et Guide Utilisateur")
    print("Document 2 généré dans :", p2)
