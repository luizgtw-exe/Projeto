"""Gera o DOCX do Artefato 3 e os slides PPTX usando somente a biblioteca padrão."""
from __future__ import annotations

import html
import re
import zipfile
from pathlib import Path
from xml.etree import ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
SOURCE_MD = ROOT / "entrega" / "Artefato-3-Comparativo-e-Questoes.md"


def esc(value: str) -> str:
    return html.escape(value, quote=False)


def markdown_runs(line: str) -> str:
    chunks = re.split(r"(\*\*.*?\*\*|`.*?`)", line)
    output = []
    for chunk in chunks:
        if not chunk:
            continue
        bold = chunk.startswith("**") and chunk.endswith("**")
        code = chunk.startswith("`") and chunk.endswith("`")
        text = chunk[2:-2] if bold or code else chunk
        props = "<w:rPr><w:b/></w:rPr>" if bold else ""
        output.append(f"<w:r>{props}<w:t xml:space=\"preserve\">{esc(text)}</w:t></w:r>")
    return "".join(output)


def make_docx() -> None:
    lines = SOURCE_MD.read_text(encoding="utf-8").splitlines()
    paragraphs = []
    for raw in lines:
        line = raw.strip()
        if not line or line == "---":
            continue
        style = "Normal"
        if line.startswith("### "):
            style, line = "Heading2", line[4:]
        elif line.startswith("## "):
            style, line = "Heading1", line[3:]
        elif line.startswith("# "):
            style, line = "Title", line[2:]
        elif line.startswith("- "):
            style, line = "ListParagraph", "•  " + line[2:]
        elif line.startswith("|"):
            if re.fullmatch(r"\|[\s|:-]+\|", line):
                continue
            line = "  ·  ".join(cell.strip() for cell in line.strip("|").split("|"))
        paragraphs.append(
            f"<w:p><w:pPr><w:pStyle w:val=\"{style}\"/></w:pPr>{markdown_runs(line)}</w:p>"
        )

    document = f'''<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
 <w:body>{''.join(paragraphs)}
  <w:sectPr><w:pgSz w:w="11906" w:h="16838"/><w:pgMar w:top="1134" w:right="1134" w:bottom="1134" w:left="1134" w:header="567" w:footer="567" w:gutter="0"/></w:sectPr>
 </w:body>
</w:document>'''
    styles = '''<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:styles xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
 <w:docDefaults><w:rPrDefault><w:rPr><w:rFonts w:ascii="Aptos" w:hAnsi="Aptos"/><w:sz w:val="21"/><w:lang w:val="pt-BR"/></w:rPr></w:rPrDefault><w:pPrDefault><w:pPr><w:spacing w:after="120" w:line="276" w:lineRule="auto"/></w:pPr></w:pPrDefault></w:docDefaults>
 <w:style w:type="paragraph" w:default="1" w:styleId="Normal"><w:name w:val="Normal"/></w:style>
 <w:style w:type="paragraph" w:styleId="Title"><w:name w:val="Title"/><w:basedOn w:val="Normal"/><w:pPr><w:keepNext/><w:spacing w:before="0" w:after="220"/></w:pPr><w:rPr><w:b/><w:color w:val="18324B"/><w:sz w:val="34"/></w:rPr></w:style>
 <w:style w:type="paragraph" w:styleId="Heading1"><w:name w:val="heading 1"/><w:basedOn w:val="Normal"/><w:next w:val="Normal"/><w:pPr><w:keepNext/><w:spacing w:before="300" w:after="120"/></w:pPr><w:rPr><w:b/><w:color w:val="087E8B"/><w:sz w:val="27"/></w:rPr></w:style>
 <w:style w:type="paragraph" w:styleId="Heading2"><w:name w:val="heading 2"/><w:basedOn w:val="Normal"/><w:next w:val="Normal"/><w:pPr><w:keepNext/><w:spacing w:before="200" w:after="80"/></w:pPr><w:rPr><w:b/><w:color w:val="18324B"/><w:sz w:val="23"/></w:rPr></w:style>
 <w:style w:type="paragraph" w:styleId="ListParagraph"><w:name w:val="List Paragraph"/><w:basedOn w:val="Normal"/><w:pPr><w:ind w:left="360"/></w:pPr></w:style>
</w:styles>'''
    content_types = '''<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
 <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/>
 <Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/><Override PartName="/word/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml"/>
</Types>'''
    rels = '''<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/></Relationships>'''
    doc_rels = '''<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/></Relationships>'''
    target = ROOT / "entrega" / "Artefato-3-Comparativo-e-Questoes.docx"
    with zipfile.ZipFile(target, "w", zipfile.ZIP_DEFLATED) as archive:
        archive.writestr("[Content_Types].xml", content_types)
        archive.writestr("_rels/.rels", rels)
        archive.writestr("word/document.xml", document)
        archive.writestr("word/styles.xml", styles)
        archive.writestr("word/_rels/document.xml.rels", doc_rels)


EMU = 9525
SLIDE_W, SLIDE_H = 1280 * EMU, 720 * EMU
NAVY, PANEL, TEAL, GOLD, WHITE, MUTED = "12263A", "1D3850", "26C6B8", "FFC857", "F4F7FA", "B8C7D6"


def a_run(text: str, size: int, color: str, bold: bool = False) -> str:
    b = ' b="1"' if bold else ""
    return (f'<a:r><a:rPr lang="pt-BR" sz="{size}"{b} dirty="0"><a:solidFill><a:srgbClr val="{color}"/></a:solidFill>'
            '<a:latin typeface="Aptos"/><a:ea typeface="Aptos"/><a:cs typeface="Aptos"/></a:rPr>'
            f'<a:t>{esc(text)}</a:t></a:r>')


def text_shape(shape_id: int, name: str, x: int, y: int, w: int, h: int,
               lines: list[tuple[str, int, str, bool]], align: str = "l") -> str:
    paragraphs = []
    for text, size, color, bold in lines:
        paragraphs.append(
            f'<a:p><a:pPr algn="{align}"/>{a_run(text, size, color, bold)}</a:p>'
        )
    return (f'<p:sp><p:nvSpPr><p:cNvPr id="{shape_id}" name="{esc(name)}"/><p:cNvSpPr txBox="1"/><p:nvPr/></p:nvSpPr>'
            f'<p:spPr><a:xfrm><a:off x="{x*EMU}" y="{y*EMU}"/><a:ext cx="{w*EMU}" cy="{h*EMU}"/></a:xfrm><a:prstGeom prst="rect"><a:avLst/></a:prstGeom><a:noFill/><a:ln><a:noFill/></a:ln></p:spPr>'
            '<p:txBody><a:bodyPr wrap="square" lIns="0" tIns="0" rIns="0" bIns="0" anchor="t"><a:spAutoFit/></a:bodyPr><a:lstStyle/>'
            f'{"".join(paragraphs)}</p:txBody></p:sp>')


def rect_shape(shape_id: int, name: str, x: int, y: int, w: int, h: int,
               fill: str, radius: bool = True) -> str:
    geom = "roundRect" if radius else "rect"
    return (f'<p:sp><p:nvSpPr><p:cNvPr id="{shape_id}" name="{esc(name)}"/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>'
            f'<p:spPr><a:xfrm><a:off x="{x*EMU}" y="{y*EMU}"/><a:ext cx="{w*EMU}" cy="{h*EMU}"/></a:xfrm><a:prstGeom prst="{geom}"><a:avLst/></a:prstGeom>'
            f'<a:solidFill><a:srgbClr val="{fill}"/></a:solidFill><a:ln w="0"><a:noFill/></a:ln></p:spPr></p:sp>')


def make_slide_xml(index: int, section: str, title: str, cards: list[dict], total: int = 10, foot: str = "Equipe 03  •  Trabalho Final Backend  •  C# / ASP.NET Core") -> str:
    shapes = [rect_shape(2, "Fundo", 0, 0, 1280, 720, NAVY, False)]
    shapes.append(rect_shape(3, "Faixa superior", 64, 44, 8, 46, TEAL, False))
    shapes.append(text_shape(4, "Seção", 88, 46, 800, 24, [(section.upper(), 1100, TEAL, True)]))
    shapes.append(text_shape(5, "Título", 64, 93, 1148, 64, [(title, 2900, WHITE, True)]))
    next_id = 6
    for card in cards:
        x, y, w, h = card["box"]
        shapes.append(rect_shape(next_id, f"Cartão {next_id}", x, y, w, h, card.get("fill", PANEL)))
        next_id += 1
        text_lines = [(card["heading"], card.get("heading_size", 1650), card.get("heading_color", GOLD), True)]
        for item in card.get("lines", []):
            if isinstance(item, tuple):
                text_lines.append(item)
            else:
                text_lines.append((item, card.get("body_size", 1450), card.get("body_color", WHITE), False))
        shapes.append(text_shape(next_id, f"Texto cartão {next_id}", x + 22, y + 20, w - 44, h - 34, text_lines))
        next_id += 1
    shapes.append(rect_shape(next_id, "Rodapé linha", 64, 672, 1152, 2, "37516A", False))
    shapes.append(text_shape(next_id + 1, "Rodapé", 64, 684, 1000, 20, [(foot, 900, MUTED, False)]))
    shapes.append(text_shape(next_id + 2, "Número", 1150, 682, 60, 24, [(f"{index:02d} / {total:02d}", 900, TEAL, True)], "r"))
    return f'''<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<p:sld xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships" xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main">
 <p:cSld name="Slide {index}"><p:spTree><p:nvGrpSpPr><p:cNvPr id="1" name=""/><p:cNvGrpSpPr/><p:nvPr/></p:nvGrpSpPr><p:grpSpPr><a:xfrm><a:off x="0" y="0"/><a:ext cx="0" cy="0"/><a:chOff x="0" y="0"/><a:chExt cx="0" cy="0"/></a:xfrm></p:grpSpPr>{''.join(shapes)}</p:spTree></p:cSld><p:clrMapOvr><a:masterClrMapping/></p:clrMapOvr></p:sld>'''


def slides_content() -> list[tuple[str, str, list[dict]]]:
    return [
        ("Apresentação", "Estoque e Pedidos", [
            {"box": (64, 210, 590, 248), "heading": "API RESTFUL  •  EQUIPE 03", "heading_size": 1900,
             "lines": [("C# 14  /  ASP.NET Core 10", 2400, WHITE, True), ("EF Core  •  SQLite  •  JWT  •  REST", 1500, MUTED, False),
                       ("Luiz Gato  •  Gerson Fujimoto", 1300, GOLD, True),
                       ("João Pedro  •  Ana Julia", 1300, GOLD, True)]},
            {"box": (700, 210, 516, 248), "heading": "DOMÍNIO", "lines": [("Cadastro de produtos", 1800, WHITE, True),
                       ("Estoque consistente", 1800, WHITE, True), ("Pedidos por usuário", 1800, WHITE, True),
                       ("API local demonstrada com Postman", 1350, MUTED, False)]},
        ]),
        ("Visão geral", "O problema e a proposta", [
            {"box": (64, 205, 350, 350), "heading": "PROBLEMA", "lines": ["Planilhas separadas", "Divergência de estoque", "Pedidos sem histórico confiável"]},
            {"box": (465, 205, 350, 350), "heading": "API", "lines": ["Catálogo centralizado", "CRUD de produtos", "Pedido valida e reserva estoque"]},
            {"box": (866, 205, 350, 350), "heading": "ESCOPO", "lines": ["JWT nas escritas e pedidos", "Persistência SQLite", "Sem pagamento ou front-end"]},
        ]),
        ("REST • Objeto 552", "Rotas claras, respostas semânticas", [
            {"box": (64, 205, 540, 360), "heading": "PRODUTOS", "lines": ["GET /api/products  →  200", "POST /api/products  →  201 + Location", "PUT /api/products/{id}  →  200", "DELETE /api/products/{id}  →  204", "POST e alterações exigem JWT"]},
            {"box": (676, 205, 540, 360), "heading": "AUTENTICAÇÃO E PEDIDOS", "lines": ["POST /api/auth/register  →  201", "POST /api/auth/login  →  200", "POST /api/orders  →  201", "Estoque insuficiente  →  409", "Entrada inválida  →  400  •  sem token  →  401"]},
        ]),
        ("Arquitetura • Objeto 555", "Cada camada tem uma responsabilidade", [
            {"box": (64, 210, 350, 330), "heading": "1  •  CONTROLLERS", "lines": ["Rotas e códigos HTTP", "DTOs e validação", "JWT via [Authorize]"]},
            {"box": (465, 210, 350, 330), "heading": "2  •  SERVIÇOS", "lines": ["Casos de uso", "Transação de pedido", "Coordena repositórios"]},
            {"box": (866, 210, 350, 330), "heading": "3  •  DOMÍNIO + DADOS", "lines": ["Produto protege estoque", "Pedido protege status", "EF Core / SQLite"]},
            {"box": (64, 560, 1152, 72), "heading": "Middleware global → Problem Details", "heading_size": 1500,
             "lines": [("400  •  401  •  403  •  404  •  409  •  500", 1250, MUTED, False)]},
        ]),
        ("Persistência • Objeto 553", "Modelo de dados e integridade", [
            {"box": (64, 205, 256, 310), "heading": "USUÁRIO", "lines": ["id", "nome", "email único", "hash de senha"]},
            {"box": (346, 205, 256, 310), "heading": "PRODUTO", "lines": ["id", "SKU único", "preço", "estoque ≥ 0"]},
            {"box": (628, 205, 256, 310), "heading": "PEDIDO", "lines": ["id / dono", "status", "total", "data"]},
            {"box": (910, 205, 306, 310), "heading": "ITEM DO PEDIDO", "lines": ["produto snapshot", "quantidade", "preço aplicado"]},
            {"box": (64, 548, 1152, 84), "heading": "Pedido + itens + baixa de estoque são confirmados juntos em transação SQLite.", "heading_size": 1450,
             "lines": [("Cancelamento do pedido pendente devolve estoque uma vez.", 1250, MUTED, False)]},
        ]),
        ("Segurança • Objeto 554", "JWT, senhas e escopo do usuário", [
            {"box": (64, 205, 540, 355), "heading": "FLUXO", "lines": ["1. Registro/login público", "2. PasswordHasher armazena PBKDF2", "3. API emite JWT com expiração", "4. Bearer token identifica chamadas protegidas", "5. Pedidos filtrados pelo dono"]},
            {"box": (676, 205, 540, 355), "heading": "RESPOSTAS", "lines": ["401  →  token ausente ou inválido", "403  →  pedido pertence a outro usuário", "404  →  recurso não encontrado", "409  →  SKU/estoque/transição em conflito", "Segredo local no .env", "Nunca versionar o segredo real"]},
        ]),
        ("Regras de negócio", "Estoque consistente e pedidos rastreáveis", [
            {"box": (64, 205, 540, 355), "heading": "CRIAÇÃO DO PEDIDO", "lines": ["Pedido precisa ter ao menos um item", "Produto inexistente → 404", "Estoque insuficiente → 409", "Pedido, itens e baixa são transacionais"]},
            {"box": (676, 205, 540, 355), "heading": "CANCELAMENTO", "lines": ["Pedido pendente pode ser cancelado", "Estoque é devolvido uma vez", "Pedido concluído mantém o histórico", "Item guarda preço e nome da compra"]},
        ]),
        ("Demonstração", "Fluxo de demonstração", [
            {"box": (64, 205, 350, 350), "heading": "INICIAR", "lines": ["Iniciar servidor e SQLite", "Registrar usuário ou fazer login", "Usar o token Bearer"]},
            {"box": (465, 205, 350, 350), "heading": "OPERAR", "lines": ["Criar e listar produto", "Conferir rota protegida", "Criar pedido", "Verificar baixa no estoque"]},
            {"box": (866, 205, 350, 350), "heading": "CONFERIR", "lines": ["Cancelar pedido pendente", "Confirmar retorno do estoque", "Consultar histórico", "Explicar a transação"]},
        ]),
        ("Fechamento", "C# e Node.js resolvem os mesmos fundamentos", [
            {"box": (64, 205, 540, 350), "heading": "COMPARAÇÃO", "lines": ["Express: middleware e rotas por funções", "ASP.NET: Controllers + pipeline", "EF Core ↔ ORM escolhido no Node", "JWT Bearer ↔ middleware JWT"]},
            {"box": (676, 205, 540, 350), "heading": "IDEIA CENTRAL", "lines": ["A ferramenta muda; contrato REST, transação e autorização continuam essenciais.", "Todos contribuem no código e histórico de commits."]},
        ]),
        ("Validação", "Evidências dos testes automatizados", [
            {"box": (64, 205, 540, 360), "heading": "EXECUÇÃO", "lines": ["GitHub Actions • .NET 10", "dotnet test EstoquePedidos.sln", "5 aprovados  •  0 falhos  •  0 ignorados", "Relatório TRX disponível na execução do workflow"]},
            {"box": (676, 205, 540, 360), "heading": "CENÁRIOS COBERTOS", "lines": ["Sem token em rota protegida → 401", "Criação/leitura autenticada → 201 / 200", "SKU repetido → 409", "Pedido de outro usuário → 403", "Estoque insuficiente preserva saldo → 409"]},
            {"box": (64, 572, 1152, 84), "heading": "EXECUÇÃO #4  •  TODOS OS TESTES APROVADOS", "heading_size": 1500,
             "lines": [("Evidência: github.com/luizgtw-exe/Projeto/actions/runs/47738613036", 1100, MUTED, False),
                       ("Relatório TRX anexado à execução do workflow.", 1100, MUTED, False)]},
        ]),
    ]


def make_pptx() -> None:
    content = slides_content()
    slides = [make_slide_xml(i, section, title, cards) for i, (section, title, cards) in enumerate(content, 1)]
    slide_overrides = "".join(
        f'<Override PartName="/ppt/slides/slide{i}.xml" ContentType="application/vnd.openxmlformats-officedocument.presentationml.slide+xml"/>'
        for i in range(1, len(slides) + 1)
    )
    content_types = f'''<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
 <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/>
 <Override PartName="/ppt/presentation.xml" ContentType="application/vnd.openxmlformats-officedocument.presentationml.presentation.main+xml"/>
 <Override PartName="/ppt/slideMasters/slideMaster1.xml" ContentType="application/vnd.openxmlformats-officedocument.presentationml.slideMaster+xml"/>
 <Override PartName="/ppt/slideLayouts/slideLayout1.xml" ContentType="application/vnd.openxmlformats-officedocument.presentationml.slideLayout+xml"/>
 <Override PartName="/ppt/theme/theme1.xml" ContentType="application/vnd.openxmlformats-officedocument.theme+xml"/>{slide_overrides}
</Types>'''
    root_rels = '''<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="ppt/presentation.xml"/></Relationships>'''
    slide_ids = "".join(f'<p:sldId id="{255+i}" r:id="rId{i+1}"/>' for i in range(len(slides)))
    presentation = f'''<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<p:presentation xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships" xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main">
 <p:sldMasterIdLst><p:sldMasterId id="2147483648" r:id="rId1"/></p:sldMasterIdLst><p:sldIdLst>{slide_ids}</p:sldIdLst><p:sldSz cx="{SLIDE_W}" cy="{SLIDE_H}" type="wide"/><p:notesSz cx="6858000" cy="9144000"/>
</p:presentation>'''
    presentation_rels = ['<Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideMaster" Target="slideMasters/slideMaster1.xml"/>']
    presentation_rels.extend(
        f'<Relationship Id="rId{i+1}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/slide" Target="slides/slide{i}.xml"/>'
        for i in range(1, len(slides)+1)
    )
    prs_rels = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">' + ''.join(presentation_rels) + '</Relationships>'
    group = '<p:nvGrpSpPr><p:cNvPr id="1" name=""/><p:cNvGrpSpPr/><p:nvPr/></p:nvGrpSpPr><p:grpSpPr><a:xfrm><a:off x="0" y="0"/><a:ext cx="0" cy="0"/><a:chOff x="0" y="0"/><a:chExt cx="0" cy="0"/></a:xfrm></p:grpSpPr>'
    master = f'''<?xml version="1.0" encoding="UTF-8" standalone="yes"?><p:sldMaster xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships" xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main"><p:cSld><p:spTree>{group}</p:spTree></p:cSld><p:clrMap accent1="accent1" accent2="accent2" accent3="accent3" accent4="accent4" accent5="accent5" accent6="accent6" bg1="lt1" bg2="lt2" tx1="dk1" tx2="dk2" hlink="hlink" folHlink="folHlink"/><p:sldLayoutIdLst><p:sldLayoutId id="1" r:id="rId1"/></p:sldLayoutIdLst><p:txStyles><p:titleStyle/><p:bodyStyle/><p:otherStyle/></p:txStyles></p:sldMaster>'''
    layout = f'''<?xml version="1.0" encoding="UTF-8" standalone="yes"?><p:sldLayout xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships" xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main" type="blank" preserve="1"><p:cSld name="Blank"><p:spTree>{group}</p:spTree></p:cSld><p:clrMapOvr><a:masterClrMapping/></p:clrMapOvr></p:sldLayout>'''
    theme = f'''<?xml version="1.0" encoding="UTF-8" standalone="yes"?><a:theme xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main" name="EstoquePedidos"><a:themeElements><a:clrScheme name="EstoquePedidos"><a:dk1><a:srgbClr val="{NAVY}"/></a:dk1><a:lt1><a:srgbClr val="FFFFFF"/></a:lt1><a:dk2><a:srgbClr val="18324B"/></a:dk2><a:lt2><a:srgbClr val="F4F7FA"/></a:lt2><a:accent1><a:srgbClr val="{TEAL}"/></a:accent1><a:accent2><a:srgbClr val="{GOLD}"/></a:accent2><a:accent3><a:srgbClr val="4472C4"/></a:accent3><a:accent4><a:srgbClr val="70AD47"/></a:accent4><a:accent5><a:srgbClr val="ED7D31"/></a:accent5><a:accent6><a:srgbClr val="A5A5A5"/></a:accent6><a:hlink><a:srgbClr val="0563C1"/></a:hlink><a:folHlink><a:srgbClr val="954F72"/></a:folHlink></a:clrScheme><a:fontScheme name="Aptos"><a:majorFont><a:latin typeface="Aptos Display"/></a:majorFont><a:minorFont><a:latin typeface="Aptos"/></a:minorFont></a:fontScheme><a:fmtScheme name="Simple"><a:fillStyleLst><a:solidFill><a:schemeClr val="phClr"/></a:solidFill><a:solidFill><a:schemeClr val="phClr"/></a:solidFill><a:solidFill><a:schemeClr val="phClr"/></a:solidFill></a:fillStyleLst><a:lnStyleLst><a:ln w="6350"><a:solidFill><a:schemeClr val="phClr"/></a:solidFill></a:ln><a:ln w="12700"><a:solidFill><a:schemeClr val="phClr"/></a:solidFill></a:ln><a:ln w="19050"><a:solidFill><a:schemeClr val="phClr"/></a:solidFill></a:ln></a:lnStyleLst><a:effectStyleLst><a:effectStyle><a:effectLst/></a:effectStyle><a:effectStyle><a:effectLst/></a:effectStyle><a:effectStyle><a:effectLst/></a:effectStyle></a:effectStyleLst><a:bgFillStyleLst><a:solidFill><a:schemeClr val="phClr"/></a:solidFill><a:solidFill><a:schemeClr val="phClr"/></a:solidFill><a:solidFill><a:schemeClr val="phClr"/></a:solidFill></a:bgFillStyleLst></a:fmtScheme></a:themeElements></a:theme>'''

    target = ROOT / "entrega" / "Artefato-4-Slides.pptx"
    with zipfile.ZipFile(target, "w", zipfile.ZIP_DEFLATED) as archive:
        archive.writestr("[Content_Types].xml", content_types)
        archive.writestr("_rels/.rels", root_rels)
        archive.writestr("ppt/presentation.xml", presentation)
        archive.writestr("ppt/_rels/presentation.xml.rels", prs_rels)
        archive.writestr("ppt/slideMasters/slideMaster1.xml", master)
        archive.writestr("ppt/slideMasters/_rels/slideMaster1.xml.rels", '''<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideLayout" Target="../slideLayouts/slideLayout1.xml"/><Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme" Target="../theme/theme1.xml"/></Relationships>''')
        archive.writestr("ppt/slideLayouts/slideLayout1.xml", layout)
        archive.writestr("ppt/slideLayouts/_rels/slideLayout1.xml.rels", '''<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideMaster" Target="../slideMasters/slideMaster1.xml"/></Relationships>''')
        archive.writestr("ppt/theme/theme1.xml", theme)
        for i, slide in enumerate(slides, 1):
            archive.writestr(f"ppt/slides/slide{i}.xml", slide)
            archive.writestr(f"ppt/slides/_rels/slide{i}.xml.rels", '''<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideLayout" Target="../slideLayouts/slideLayout1.xml"/></Relationships>''')


def validate_packages() -> None:
    for path in (ROOT / "entrega" / "Artefato-3-Comparativo-e-Questoes.docx", ROOT / "entrega" / "Artefato-4-Slides.pptx"):
        with zipfile.ZipFile(path) as archive:
            bad_file = archive.testzip()
            if bad_file:
                raise RuntimeError(f"Arquivo corrompido: {path} ({bad_file})")
            for name in archive.namelist():
                if name.endswith((".xml", ".rels")):
                    ET.fromstring(archive.read(name))
        print(f"OK: {path.relative_to(ROOT)} ({path.stat().st_size:,} bytes)")
    postman = ROOT / "docs" / "estoque-pedidos.postman_collection.json"
    import json
    json.loads(postman.read_text(encoding="utf-8"))
    print(f"OK: {postman.relative_to(ROOT)}")


if __name__ == "__main__":
    make_docx()
    make_pptx()
    validate_packages()
