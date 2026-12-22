# SuperWindows Server — Visual Design System (`DESIGN.md`)

**Direction:** *Precision Infrastructure — Marine, Teal, Cobalt & Copper*  
**Domain:** Global Windows Dedicated Server & Enterprise Bare-Metal Infrastructure  
**Scope:** Homepage visual refinement (`body[data-home="true"]` via `wwwroot/css/home-visual-identity.css`), preserving all existing copy, HTML structure, section order, grid geometry, tabs, pricing, and calculator logic.

---

## 1. Colour Palette & Roles

| Role | Token | HEX | Usage |
|---|---|---|---|
| **Primary (Deep Marine)** | `--sws-marine` | `#0A1F33` | Primary headings, dark section canvas, comparison header, footer, deep contrast anchors |
| **Primary Deep (Abyssal Marine)** | `--sws-marine-deep` | `#061320` | Directional dark gradients, announcement bar, footer base |
| **Secondary (Rich Teal)** | `--sws-teal` | `#0D7A72` | Infrastructure/reliability accents, secondary badges, alternating card category accents |
| **Teal Bright (Gloss Accent)** | `--sws-teal-bright` | `#14B8A6` | Active dark-mode highlights, slider progress/focus, glossy dark-card rim accents |
| **Cobalt (Primary Action)** | `--sws-cobalt` | `#2557D6` | Primary CTAs, active tabs, focus rings, key interactive controls |
| **Cobalt Hover** | `--sws-cobalt-hover` | `#1D44B0` | Primary CTA hover state |
| **Warm Copper (Highlight Accent)** | `--sws-copper` | `#C2591F` | Savings/value emphasis, featured plan rim, warm contrast against cool marine/teal |
| **Copper Glow / Tint** | `--sws-copper-soft` | `#FDF3EC` | Warm-tinted highlight pills, copper icon-box backgrounds (`#F5D8C5` border) |
| **Teal Tint** | `--sws-teal-tint` | `#E4F5F3` | Teal icon-box fills, SLA/uptime badges (`#A8DFD9` border) |
| **Cobalt Tint** | `--sws-cobalt-tint` | `#E8EFFD` | Cobalt icon-box fills, active nav/pill tints |
| **Marine Tint** | `--sws-marine-tint` | `#E6EDF5` | Hardware/architecture icon-box fills, subtle table highlights |

### Contrast Guarantees (WCAG AA)
- Body copy `#243447` on `#FFFFFF` / `#EEF3F8` / `#E9F3F2`: **>= 10.5:1**
- Muted copy `#4B5E73` on light surfaces: **>= 5.8:1**
- White `#FFFFFF` on Marine `#0A1F33`, Teal `#0D7A72`, Cobalt `#2557D6`, Copper `#B44D16`: **>= 4.6:1**

---

## 2. Section Background Rhythm (Eliminating White Dominance)

Consecutive homepage sections alternate intentionally across **dark marine**, **glacier slate**, **sea-mist teal**, and **warm alabaster**:

1. **Top Announcement & Sticky Header:** Deep Marine `#061320` announcement bar; translucent frosted-pearl `#F8FAFC` (`rgba(248, 250, 252, 0.90)` + `backdrop-filter: blur(12px)`) sticky header with crisp bottom border.
2. **Hero (`_Hero.cshtml`):** Rich atmospheric **Deep Marine (`#061320` → `#0D2842`)** hero stage with subtle radial teal (`rgba(20, 184, 166, 0.16)`) and cobalt (`rgba(37, 87, 214, 0.18)`) light sources, crisp white display typography, copper-gold highlight accent, and a glossy framed media showcase card.
3. **Key Benefits (`_KeyBenefits.cshtml`):** **Sea-Mist Teal-Slate (`#EBF4F3`)** tinted canvas with radial corner light and category-tinted cards.
4. **Pricing (`_PricingSection.cshtml`):** **Cool Glacier Slate (`#EDF2F8`)** canvas so white/pearl-glaze pricing cards pop with dimensional lift and specular top edges.
5. **Calculator (`_VpsCalculator.cshtml`):** **Warm Alabaster (`#F4F1EC`)** outer canvas framing the **Abyssal Marine (`#071A2C` → `#0E2D47`)** glossy calculator console with frosted-glass summary panel.
6. **Management & Migration (`_DedicatedManagementStrip.cshtml`):** **Mist Slate (`#E8EEF6`)** canvas with dual-accented cards (Cobalt vs Copper/Teal).
7. **Feature Tabs (`_FeatureTabs.cshtml`):** **Deep Marine (`#0A1F33`)** dark band with crisp dark-glass feature cards and luminous teal/cobalt/copper icon badges — breaking mid-page light monotony.
8. **Platform Comparison (`_DedicatedComparisonTable.cshtml`):** **Cool Glacier (`#EEF3F8`)** canvas with rich Marine table header, cobalt/teal/copper column top-borders, and crisp row hover.
9. **FAQ (`_FaqAccordion.cshtml`):** **Sea-Mist (`#EBF3F2`)** canvas with elevated white accordion items and teal/cobalt active indicators.
10. **CTA Banner (`_CtaBanner.cshtml`):** **Deep Marine-to-Teal** directional gradient (`#081828` → `#0D3B46`) with copper/cobalt action contrast.
11. **Enquiry Section (`_DedicatedEnquirySection.cshtml`):** **Warm Alabaster (`#F3F0EA`)** canvas framing an elevated pearl-white form card with specular top border.
12. **Footer (`_Footer.cshtml`):** **Abyssal Marine (`#061320`)** anchored base.

---

## 3. Card Surfaces & Category-Specific Treatments

- **Glossy Specular Rim:** Cards use `inset 0 1px 0 rgba(255, 255, 255, 0.85)` (light cards) or `inset 0 1px 0 rgba(255, 255, 255, 0.14)` (dark cards) plus a subtle 2-stop vertical surface gradient (`#FFFFFF → #F7FAFD`) for physical sheen.
- **Category Differentiation (`nth-child` / section-scoped):**
  - **Key Benefits (6 cards):** Cycles purposefully across **Cobalt** (compute/hardware), **Rich Teal** (network/uptime), and **Warm Copper** (security/RAID/control) top-edge accents and tinted hover borders.
  - **Pricing Cards (4 cards):** Distinct elevated white-pearl cards with `tabular-nums` pricing, subtle top-edge sheen, and **Copper-accented** savings pills / featured highlight on the 2nd tier (`nth-child(2)`).
  - **Management Strip (2 cards):** Card 1 (Standard/Self) uses **Marine/Cobalt** accents; Card 2 (Managed) uses **Teal/Copper** accents.
  - **Feature Tabs (dark band):** Translucent dark marine glass (`rgba(255, 255, 255, 0.06)` + `1px solid rgba(255, 255, 255, 0.14)`) with luminous tinted icons.

---

## 4. Icon Colour System

- No uniform `#EAF1FE` pale-blue square across the page.
- Icons use a **44×44px** (`12px` radius) layered squircle with a 2-stop gradient, `1px` matching border, and subtle inner specular highlight:
  - **Cobalt:** `linear-gradient(135deg, #EEF4FF 0%, #DCE7FE 100%)`, stroke `#1D44B0`
  - **Teal:** `linear-gradient(135deg, #E8F8F6 0%, #CBEFEA 100%)`, stroke `#0D7A72`
  - **Copper:** `linear-gradient(135deg, #FEF5EE 0%, #FBE2D0 100%)`, stroke `#C2591F`
  - **Marine:** `linear-gradient(135deg, #EDF2F8 0%, #D9E4F0 100%)`, stroke `#0A1F33`
- Hovering a card transitions its icon container to the solid saturated accent with `#FFFFFF` stroke and a soft coloured shadow.

---

## 5. Typography Hierarchy

- **Display / Headings:** `'Space Grotesk', 'Plus Jakarta Sans', system-ui, sans-serif` (`700` weight, tight tracking `-0.025em`)
  - `h1.hero-title`: `clamp(2rem, 3.2vw, 2.65rem)`, line-height `1.14`
  - `h2.section-title`: `clamp(1.65rem, 2.4vw, 2.1rem)`, line-height `1.18`
  - `h3`: `1.18rem`, line-height `1.28`, `font-weight: 700`
  - `.plan-price`, `.calc-price`: `'Space Grotesk'`, `font-variant-numeric: tabular-nums`
- **Body / UI:** `'Plus Jakarta Sans', system-ui, sans-serif` (`15px`, line-height `1.62`)

---

## 6. Borders, Shadows, Gloss, Focus & Motion

- **Radius Scale (R-11):** `10px` (buttons/inputs), `12px` (icon squircles), `16px` (cards/accordions), `22px` (hero showcase, calculator console, comparison wrapper), `999px` (eyebrow pills, tab bars, billing switch).
- **Glossy & Dimensional Shadows (R-12):** Layered ambient + contact shadow (`0 12px 28px -12px rgba(6, 19, 32, 0.14), 0 3px 8px -3px rgba(6, 19, 32, 0.06)`) with inner specular top highlight.
- **Buttons:** Primary buttons use a vertical glossy gradient (`#2F63E6 → #1F4AC0`) with `inset 0 1px 0 rgba(255, 255, 255, 0.28)` and crisp hover lift (`-1px`); secondary buttons use crisp `1.5px` borders with tinted hover fills.
- **Accessibility & Motion:** High-contrast `:focus-visible` `2px` cobalt/teal outline with `2px` offset; `@media (prefers-reduced-motion: reduce)` disables transforms and transitions cleanly.
- **Responsive Breakpoints:** Preserves `1280px+` (4-col pricing), `1024px–1279px` (2-col pricing), and `390px–1023px` (1-col stacked) with zero horizontal overflow.
