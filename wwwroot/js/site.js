(function () {
  'use strict';

  // 1. Sticky header border on scroll
  var header = document.getElementById('site-header');
  if (header) {
    var onScroll = function () {
      header.classList.toggle('is-scrolled', window.scrollY > 8);
    };
    window.addEventListener('scroll', onScroll, { passive: true });
    onScroll();
  }

  // 2. Active menu item highlight
  var currentPath = window.location.pathname.replace(/\/+$/, '').toLowerCase() || '/';
  document.querySelectorAll('.nav-link, .mobile-nav-link').forEach(function (link) {
    var href = (link.getAttribute('href') || '').replace(/\/+$/, '').toLowerCase();
    if (href && href === currentPath) {
      link.classList.add('is-active');
    }
  });

  // 3. Mobile menu (below 900px)
  var mobileToggle = document.getElementById('mobile-menu-toggle');
  var mobileDrawer = document.getElementById('mobile-drawer');
  var mobileClose = document.getElementById('mobile-menu-close');
  var mobileBackdrop = document.getElementById('mobile-drawer-backdrop');

  var setDrawerOpen = function (open) {
    if (!mobileDrawer || !mobileToggle) return;
    mobileDrawer.classList.toggle('is-open', open);
    mobileDrawer.setAttribute('aria-hidden', open ? 'false' : 'true');
    mobileToggle.setAttribute('aria-expanded', open ? 'true' : 'false');
    if (open && mobileClose) {
      mobileClose.focus();
    } else if (!open) {
      mobileToggle.focus();
    }
  };

  if (mobileToggle && mobileDrawer) {
    mobileToggle.addEventListener('click', function () {
      setDrawerOpen(true);
    });
    if (mobileClose) {
      mobileClose.addEventListener('click', function () {
        setDrawerOpen(false);
      });
    }
    if (mobileBackdrop) {
      mobileBackdrop.addEventListener('click', function () {
        setDrawerOpen(false);
      });
    }
    mobileDrawer.querySelectorAll('a').forEach(function (link) {
      link.addEventListener('click', function () {
        setDrawerOpen(false);
      });
    });
    document.addEventListener('keydown', function (e) {
      if (e.key === 'Escape' && mobileDrawer.classList.contains('is-open')) {
        setDrawerOpen(false);
      }
    });
  }

  // 4. FAQ accordion (only one open at a time)
  var faqTriggers = document.querySelectorAll('[data-faq-trigger]');
  faqTriggers.forEach(function (btn) {
    btn.addEventListener('click', function () {
      var willOpen = btn.getAttribute('aria-expanded') !== 'true';
      faqTriggers.forEach(function (other) {
        var otherPanelId = other.getAttribute('aria-controls');
        var otherPanel = otherPanelId ? document.getElementById(otherPanelId) : null;
        var otherItem = other.closest('.faq-item');
        other.setAttribute('aria-expanded', 'false');
        if (otherPanel) otherPanel.hidden = true;
        if (otherItem) otherItem.classList.remove('is-open');
      });
      if (willOpen) {
        var panelId = btn.getAttribute('aria-controls');
        var panel = panelId ? document.getElementById(panelId) : null;
        var item = btn.closest('.faq-item');
        btn.setAttribute('aria-expanded', 'true');
        if (panel) panel.hidden = false;
        if (item) item.classList.add('is-open');
      }
    });
  });

  // 4b. FAQ category filter pills
  document.querySelectorAll('[data-faq-tabs]').forEach(function (tabBar) {
    var tabButtons = tabBar.querySelectorAll('[data-faq-cat]');
    var section = tabBar.closest('section');
    var items = section ? section.querySelectorAll('[data-faq-item]') : [];

    tabButtons.forEach(function (btn) {
      btn.addEventListener('click', function () {
        var cat = btn.getAttribute('data-faq-cat');
        tabButtons.forEach(function (t) {
          t.setAttribute('aria-selected', t === btn ? 'true' : 'false');
          t.tabIndex = t === btn ? 0 : -1;
        });
        items.forEach(function (item) {
          var itemCat = item.getAttribute('data-faq-category');
          item.hidden = !(cat === 'all' || itemCat === cat);
        });
      });
    });
  });

  // 4c. Feature tabs
  document.querySelectorAll('[data-tabs]').forEach(function (tabRoot) {
    var tabs = Array.prototype.filter.call(
      tabRoot.querySelectorAll('[role="tab"]'),
      function (t) { return !t.hasAttribute('data-billing-period'); }
    );
    var panels = tabRoot.querySelectorAll('[role="tabpanel"]');

    var activateTab = function (tab) {
      var panelId = tab.getAttribute('aria-controls');
      tabs.forEach(function (t) {
        t.setAttribute('aria-selected', t === tab ? 'true' : 'false');
        t.tabIndex = t === tab ? 0 : -1;
      });
      panels.forEach(function (p) {
        p.hidden = p.id !== panelId;
      });
      if (typeof tab.scrollIntoView === 'function') {
        tab.scrollIntoView({ behavior: 'smooth', inline: 'nearest', block: 'nearest' });
      }
    };

    tabs.forEach(function (tab, index) {
      tab.addEventListener('click', function () {
        activateTab(tab);
      });
      tab.addEventListener('keydown', function (e) {
        if (e.key === 'ArrowRight' || e.key === 'ArrowLeft') {
          var next = e.key === 'ArrowRight' ? (index + 1) % tabs.length : (index - 1 + tabs.length) % tabs.length;
          tabs[next].focus();
          activateTab(tabs[next]);
        }
      });
    });
  });

  // 4d. FAQ live search
  var faqSearch = document.querySelector('[data-faq-search]');
  if (faqSearch) {
    faqSearch.addEventListener('input', function () {
      var q = faqSearch.value.trim().toLowerCase();
      document.querySelectorAll('[data-faq-item]').forEach(function (item) {
        var text = item.textContent.toLowerCase();
        item.hidden = q.length > 0 && text.indexOf(q) === -1;
      });
    });
  }

  // 4c. Calculator sliders (updates labels only, no prices)
  document.querySelectorAll('[data-calc-target]').forEach(function (slider) {
    var update = function () {
      var target = document.getElementById(slider.getAttribute('data-calc-target'));
      var unit = slider.getAttribute('data-calc-unit') || '';
      if (target) {
        target.textContent = slider.value + unit;
      }
    };
    slider.addEventListener('input', update);
    update();
  });

  // 5. Plan cards & Support tier buttons: pre-select plan/tier in enquiry form
  document.querySelectorAll('[data-select-plan]').forEach(function (btn) {
    btn.addEventListener('click', function (e) {
      var planName = btn.getAttribute('data-select-plan');
      var supportSelect = document.getElementById('Enquiry_SupportLevel');
      var select = supportSelect || document.querySelector('#enquiry select');
      if (select && planName) {
        for (var i = 0; i < select.options.length; i++) {
          if (select.options[i].value === planName || select.options[i].text === planName) {
            select.selectedIndex = i;
            break;
          }
        }
      }
      if (supportSelect && planName) {
        var notesEl = document.getElementById('Enquiry_Notes');
        if (notesEl) {
          notesEl.value = 'I would like to discuss the ' + planName + ' support level for my Windows server.';
        }
        e.preventDefault();
        var enquiryEl = document.getElementById('enquiry');
        if (enquiryEl && typeof enquiryEl.scrollIntoView === 'function') {
          enquiryEl.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
      } else if (btn.hasAttribute('data-plan-cpu') && planName) {
        e.preventDefault();
        var periodLabel = activeBilling === 'yearly' ? 'Yearly' : 'Monthly';
        var currLabel = activeCurrency === 'USD' ? 'USD' : 'INR';
        var priceAttr = activeCurrency === 'USD'
          ? (activeBilling === 'yearly' ? 'data-usd-yearly' : 'data-usd-monthly')
          : (activeBilling === 'yearly' ? 'data-inr-yearly' : 'data-inr-monthly');
        var chosenPrice = btn.getAttribute(priceAttr) || '';
        var params = new URLSearchParams();
        params.set('plan', planName);
        params.set('price', chosenPrice);
        params.set('currency', currLabel);
        params.set('billing', periodLabel);
        params.set('cpu', btn.getAttribute('data-plan-cpu') || '');
        params.set('ram', btn.getAttribute('data-plan-ram') || '');
        params.set('storage', btn.getAttribute('data-plan-storage') || '');
        params.set('bandwidth', btn.getAttribute('data-plan-bandwidth') || '');
        params.set('ips', btn.getAttribute('data-plan-ips') || '2');
        params.set('raid', btn.getAttribute('data-plan-raid') || 'RAID 1 mirrored storage');
        window.location.href = '/contact?' + params.toString() + '#contact-enquiry';
      } else if (!select && planName) {
        var resInput = document.getElementById('Enquiry_ResourcesNeeded');
        var msgEl = document.getElementById('Enquiry_Message');
        if (resInput) resInput.value = 'Plan: ' + planName;
        if (msgEl) msgEl.value = 'I would like to order the ' + planName + ' plan.';
      }
    });
  });

  // 6. Enquiry forms: client-side checks for required fields and valid email
  var emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  document.querySelectorAll('form[method="post"]').forEach(function (form) {
    form.addEventListener('submit', function (e) {
      var valid = true;
      form.querySelectorAll('[required]').forEach(function (field) {
        var ok = true;
        if (field.type === 'checkbox') {
          ok = field.checked;
        } else if (field.type === 'email') {
          ok = Boolean(field.value && emailPattern.test(field.value.trim()));
        } else {
          ok = Boolean(field.value && field.value.trim());
        }

        if (!ok) {
          valid = false;
          field.classList.add('input-validation-error');
        } else {
          field.classList.remove('input-validation-error');
        }
      });

      if (!valid) {
        e.preventDefault();
        var firstInvalid = form.querySelector('.input-validation-error');
        if (firstInvalid) firstInvalid.focus();
      }
    });
  });

  // 7. Fade-in on scroll (respects prefers-reduced-motion)
  var prefersReduced = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  var fadeTargets = document.querySelectorAll('.section, .info-card, .plan-card');
  if (!prefersReduced && 'IntersectionObserver' in window && fadeTargets.length > 0) {
    var observer = new IntersectionObserver(function (entries) {
      entries.forEach(function (entry) {
        if (entry.isIntersecting) {
          entry.target.classList.add('is-visible');
          observer.unobserve(entry.target);
        }
      });
    }, { threshold: 0.05 });

    fadeTargets.forEach(function (el) {
      var rect = el.getBoundingClientRect();
      el.classList.add('fade-on-scroll');
      if (rect.top < window.innerHeight) {
        el.classList.add('is-visible');
      } else {
        observer.observe(el);
      }
    });
  }

  // 8. Header Services dropdown
  document.querySelectorAll('[data-dropdown]').forEach(function (dropdown) {
    var btn = dropdown.querySelector('.nav-dropdown-btn');
    if (!btn) return;
    btn.addEventListener('click', function (e) {
      e.stopPropagation();
      var isOpen = !dropdown.classList.contains('is-open');
      document.querySelectorAll('[data-dropdown].is-open').forEach(function (other) {
        other.classList.remove('is-open');
        var ob = other.querySelector('.nav-dropdown-btn');
        if (ob) ob.setAttribute('aria-expanded', 'false');
      });
      dropdown.classList.toggle('is-open', isOpen);
      btn.setAttribute('aria-expanded', isOpen ? 'true' : 'false');
    });
  });

  document.addEventListener('click', function (e) {
    document.querySelectorAll('[data-dropdown].is-open').forEach(function (dropdown) {
      if (!dropdown.contains(e.target)) {
        dropdown.classList.remove('is-open');
        var btn = dropdown.querySelector('.nav-dropdown-btn');
        if (btn) btn.setAttribute('aria-expanded', 'false');
      }
    });
  });

  document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape') {
      document.querySelectorAll('[data-dropdown].is-open').forEach(function (dropdown) {
        dropdown.classList.remove('is-open');
        var btn = dropdown.querySelector('.nav-dropdown-btn');
        if (btn) btn.setAttribute('aria-expanded', 'false');
      });
    }
  });

  // 9. Currency switcher (INR / USD persisted in cookie) + Monthly / Yearly billing toggle
  var activeBilling = 'monthly';
  var getCurrencyCookie = function () {
    var m = document.cookie.match(/(?:^|;\s*)sws_currency=(INR|USD)/i);
    if (m) return m[1].toUpperCase();
    return (document.body && document.body.getAttribute('data-default-currency')) || 'USD';
  };
  var activeCurrency = getCurrencyCookie();

  var applyPricing = function () {
    var isUsd = activeCurrency === 'USD';
    var isYearly = activeBilling === 'yearly';

    document.querySelectorAll('[data-currency-btn]').forEach(function (btn) {
      var match = btn.getAttribute('data-currency-btn') === activeCurrency;
      btn.classList.toggle('is-active', match);
      btn.setAttribute('aria-pressed', match ? 'true' : 'false');
    });

    document.querySelectorAll('[data-inr-label][data-usd-label]').forEach(function (el) {
      var card = el.closest('[data-vps-plan-card="true"]');
      var raw = (card && isYearly && el.hasAttribute('data-yearly-inr-label'))
        ? (isUsd ? el.getAttribute('data-yearly-usd-label') : el.getAttribute('data-yearly-inr-label'))
        : (isUsd ? el.getAttribute('data-usd-label') : el.getAttribute('data-inr-label'));
      var m = String(raw || '').trim().match(/^(INR|USD|₹|\$)\s*(.+)$/);
      if (m && el.classList.contains('plan-price')) {
        while (el.firstChild) el.removeChild(el.firstChild);
        var cur = document.createElement('span');
        cur.className = 'plan-currency';
        cur.textContent = (m[1] === 'USD' || m[1] === '$') ? '$' : '₹';
        var amt = document.createElement('span');
        amt.className = 'plan-amount';
        amt.textContent = m[2];
        el.appendChild(cur);
        el.appendChild(amt);
      } else {
        el.textContent = raw;
      }
    });

    document.querySelectorAll('[data-vps-plan-card="true"]').forEach(function (card) {
      var periodEl = card.querySelector('.plan-period[data-monthly-period]');
      if (periodEl) {
        periodEl.textContent = isYearly ? periodEl.getAttribute('data-yearly-period') : periodEl.getAttribute('data-monthly-period');
      }
      var monthlyMetaEl = card.querySelector('[data-monthly-meta]');
      if (monthlyMetaEl) {
        monthlyMetaEl.hidden = isYearly;
      }
      var savePillEl = card.querySelector('[data-save-inr]');
      if (savePillEl) {
        savePillEl.textContent = isUsd ? savePillEl.getAttribute('data-save-usd') : savePillEl.getAttribute('data-save-inr');
      }
      var origEl = card.querySelector('[data-orig-inr]');
      if (origEl) {
        if (isYearly && origEl.hasAttribute('data-yearly-orig-inr')) {
          origEl.textContent = isUsd ? origEl.getAttribute('data-yearly-orig-usd') : origEl.getAttribute('data-yearly-orig-inr');
        } else {
          origEl.textContent = isUsd ? origEl.getAttribute('data-orig-usd') : origEl.getAttribute('data-orig-inr');
        }
      }
      var metaEl = card.querySelector('[data-yearly-meta]');
      if (metaEl) {
        metaEl.hidden = !isYearly;
      }
      var eqEl = card.querySelector('[data-eq-inr]');
      if (eqEl) {
        eqEl.textContent = isUsd ? eqEl.getAttribute('data-eq-usd') : eqEl.getAttribute('data-eq-inr');
      }
      var yearlySaveEl = card.querySelector('[data-yearly-save-inr]');
      if (yearlySaveEl) {
        yearlySaveEl.textContent = isUsd ? yearlySaveEl.getAttribute('data-yearly-save-usd') : yearlySaveEl.getAttribute('data-yearly-save-inr');
      }
    });

    document.querySelectorAll('[data-usd-note]').forEach(function (note) {
      note.hidden = !isUsd;
    });

    if (typeof window.__updateVpsCalculator === 'function') {
      window.__updateVpsCalculator();
    }
  };

  var currencyButtons = document.querySelectorAll('[data-currency-btn]');
  if (currencyButtons.length > 0) {
    currencyButtons.forEach(function (btn) {
      btn.addEventListener('click', function () {
        activeCurrency = btn.getAttribute('data-currency-btn') || 'INR';
        document.cookie = 'sws_currency=' + activeCurrency + '; path=/; max-age=2592000; SameSite=Lax';
        applyPricing();
      });
    });
  }

  var billingWraps = document.querySelectorAll('[data-billing-toggle]');
  if (billingWraps.length > 0) {
    var syncBillingUI = function (period) {
      activeBilling = period === 'yearly' ? 'yearly' : 'monthly';
      billingWraps.forEach(function (wrap) {
        if (wrap.hasAttribute('data-billing-slider')) {
          wrap.setAttribute('data-active', activeBilling);
        }
        var tabs = wrap.querySelectorAll('[data-billing-period]');
        tabs.forEach(function (t) {
          var selected = (t.getAttribute('data-billing-period') || 'monthly') === activeBilling;
          t.classList.toggle('is-active', selected);
          t.setAttribute('aria-selected', selected ? 'true' : 'false');
          t.tabIndex = selected ? 0 : -1;
        });
      });
      applyPricing();
    };
    billingWraps.forEach(function (wrap) {
      var billingTabs = wrap.querySelectorAll('[data-billing-period]');
      billingTabs.forEach(function (tab, idx) {
        tab.addEventListener('click', function () {
          syncBillingUI(tab.getAttribute('data-billing-period') || 'monthly');
        });
        tab.addEventListener('keydown', function (e) {
          var next = null;
          if (e.key === 'ArrowRight') next = (idx + 1) % billingTabs.length;
          if (e.key === 'ArrowLeft') next = (idx - 1 + billingTabs.length) % billingTabs.length;
          if (next !== null) {
            e.preventDefault();
            var nextPeriod = billingTabs[next].getAttribute('data-billing-period') || 'monthly';
            billingTabs[next].focus();
            syncBillingUI(nextPeriod);
          }
        });
      });
    });
  }

  applyPricing();

  // 10. Server Calculator (VPS / Dedicated / Cloud)
  var vpsCalc = document.getElementById('vps-calculator');
  if (vpsCalc) {
    var calcMode = (vpsCalc.getAttribute('data-calc-mode') || 'vps').toLowerCase();
    var rawPlans = [];
    try {
      rawPlans = JSON.parse(vpsCalc.getAttribute('data-vps-plans') || '[]');
    } catch (e) {
      rawPlans = [];
    }
    var parseCpuNum = function (str) {
      var s = String(str || '').toLowerCase();
      if (s.indexOf('dual') !== -1) return 2;
      if (s.indexOf('quad') !== -1) return 4;
      var m = s.match(/\d+/);
      return m ? parseInt(m[0], 10) : 0;
    };
    var parseNum = function (str) {
      var m = String(str || '').match(/\d+/);
      return m ? parseInt(m[0], 10) : 0;
    };
    var parseJsonAttr = function (attr, fallback) {
      try {
        var parsed = JSON.parse(vpsCalc.getAttribute(attr) || 'null');
        return Array.isArray(parsed) && parsed.length > 0 ? parsed : fallback;
      } catch (e) {
        return fallback;
      }
    };
    var plans = rawPlans.map(function (p) {
      return {
        name: p.name,
        price: Number(p.price) || 0,
        priceUsd: Number(p.priceUsd) || 0,
        yearlyPrice: Number(p.yearlyPrice) || 0,
        yearlyPriceUsd: Number(p.yearlyPriceUsd) || 0,
        cpuNum: parseCpuNum(p.cpu),
        ramNum: parseNum(p.ram),
        diskNum: parseNum(p.disk),
        bwNum: parseNum(p.bandwidth),
        bandwidth: p.bandwidth || ''
      };
    }).sort(function (a, b) { return a.price - b.price; });

    var cpuSteps = parseJsonAttr('data-cpu-steps', [2, 4, 8]);
    var ramSteps = parseJsonAttr('data-ram-steps', [4, 8, 16, 32]);
    var diskSteps = parseJsonAttr('data-disk-steps', [50, 100, 200, 400]);

    var cpuSlider = document.getElementById('calc-cpu');
    var ramSlider = document.getElementById('calc-ram');
    var diskSlider = document.getElementById('calc-disk');
    var cpuBadge = document.getElementById('calc-cpu-val');
    var ramBadge = document.getElementById('calc-ram-val');
    var diskBadge = document.getElementById('calc-disk-val');
    var estimateLabelEl = document.getElementById('calc-estimate-label');
    var planNameEl = document.getElementById('calc-plan-name');
    var priceRowEl = document.getElementById('calc-price-row');
    var priceValEl = document.getElementById('calc-price-val');
    var pricePeriodEl = document.getElementById('calc-price-period');
    var includesEl = document.getElementById('calc-includes-line');
    var deployBtn = document.getElementById('calc-deploy-btn');

    var currentMatch = null;
    var currentSpecs = { cpu: cpuSteps[0], ram: ramSteps[0], disk: diskSteps[0] };
    var currentDedPriceText = '';
    var usdRate = 92.9139;

    var formatInr = function (n) {
      return 'INR ' + Math.round(n).toLocaleString('en-US');
    };
    var formatUsd = function (n) {
      return '$' + (n / usdRate).toFixed(2);
    };

    var findCheapestMatchingPlan = function (allPlans, specs, mode) {
      for (var i = 0; i < allPlans.length; i++) {
        var p = allPlans[i];
        var thirdOk = mode === 'cloud'
          ? true
          : (mode === 'dedicated' ? p.bwNum >= specs.disk : p.diskNum >= specs.disk);
        if (p.cpuNum >= specs.cpu && p.ramNum >= specs.ram && thirdOk) {
          return p;
        }
      }
      return null;
    };

    var formatMatchedPrice = function (plan, mode, isUsd, isYearly) {
      if (mode === 'cloud') {
        if (isUsd && plan.priceUsd > 0) {
          var usdVal = isYearly ? plan.yearlyPriceUsd : plan.priceUsd;
          return '$ ' + usdVal.toFixed(2);
        }
        var inrVal = isYearly ? plan.yearlyPrice : plan.price;
        return formatInr(inrVal);
      }
      if (mode === 'dedicated') {
        if (isUsd && plan.priceUsd > 0) {
          var dedUsdVal = isYearly ? plan.yearlyPriceUsd : plan.priceUsd;
          return '$ ' + Number(dedUsdVal).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
        }
        var dedInrVal = isYearly ? plan.yearlyPrice : plan.price;
        return '₹ ' + Math.round(dedInrVal).toLocaleString('en-US');
      }
      var vpsInrAmount = isYearly ? Math.round(plan.price * 12 * 0.8) : plan.price;
      if (isUsd && plan.priceUsd > 0) {
        var vpsUsdAmount = isYearly
          ? (plan.yearlyPriceUsd > 0 ? plan.yearlyPriceUsd : Number((plan.priceUsd * 12 * 0.8).toFixed(2)))
          : plan.priceUsd;
        return '$ ' + Number(vpsUsdAmount).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
      }
      return '₹ ' + Math.round(vpsInrAmount).toLocaleString('en-US');
    };

    var formatMatchedIncludes = function (plan, mode) {
      if (mode === 'cloud') {
        return 'Includes ' + plan.cpuNum + ' vCPUs, ' + plan.ramNum + ' GB RAM, 1 dedicated IP and automatic failover.';
      }
      if (mode === 'dedicated') {
        return 'Includes ' + plan.cpuNum + ' cores, ' + plan.ramNum + ' GB RAM, ' + plan.bandwidth + ' bandwidth and 2 free IPs.';
      }
      return 'Includes ' + plan.cpuNum + ' vCPU, ' + plan.ramNum + ' GB RAM, ' + plan.diskNum + ' GB disk and ' + plan.bandwidth + ' bandwidth.';
    };

    var summaryEl = vpsCalc.querySelector('.vps-calc-summary');

    var updateSliderProgress = function (slider) {
      if (!slider) return;
      var min = parseFloat(slider.min || '0');
      var max = parseFloat(slider.max || '100');
      var val = parseFloat(slider.value || '0');
      var pct = max > min ? ((val - min) / (max - min)) * 100 : 0;
      slider.style.setProperty('--calc-progress', pct + '%');
    };

    var deployBtnTextEl = deployBtn ? deployBtn.querySelector('span') : null;
    var defaultDeployText = deployBtnTextEl ? deployBtnTextEl.textContent : 'Start With This Plan';

    var readSliderValue = function (slider, steps, fallbackVal) {
      if (!slider) return fallbackVal;
      var raw = parseInt(slider.value, 10);
      if (isNaN(raw)) return fallbackVal;
      if (slider.getAttribute('data-direct-range') === 'true') return raw;
      return steps[raw] !== undefined ? steps[raw] : fallbackVal;
    };

    var renderCalcPrice = function (el, formatted) {
      if (!el) return;
      var text = String(formatted || '').trim();
      var m = text.match(/^(INR|USD|₹|\$)\s*(.+)$/);
      while (el.firstChild) el.removeChild(el.firstChild);
      if (m) {
        var rawSym = m[1];
        var sym = (rawSym === 'USD' || rawSym === '$') ? '$' : '₹';
        var cur = document.createElement('span');
        cur.className = 'calc-currency';
        cur.textContent = sym;
        var amt = document.createElement('span');
        amt.className = 'calc-amount';
        amt.textContent = m[2];
        el.appendChild(cur);
        el.appendChild(amt);
      } else {
        el.textContent = text;
      }
    };

    var updateVpsCalc = function () {
      var cpu = readSliderValue(cpuSlider, cpuSteps, cpuSteps[0]);
      var ram = readSliderValue(ramSlider, ramSteps, ramSteps[0]);
      var disk = diskSlider ? readSliderValue(diskSlider, diskSteps, diskSteps[0]) : 0;
      currentSpecs = { cpu: cpu, ram: ram, disk: disk };

      updateSliderProgress(cpuSlider);
      updateSliderProgress(ramSlider);
      updateSliderProgress(diskSlider);

      if (cpuBadge) cpuBadge.textContent = cpu + ((calcMode === 'vps' || calcMode === 'cloud') ? ' vCPUs' : ' cores');
      if (ramBadge) ramBadge.textContent = ram + ' GB RAM';
      if (diskBadge) diskBadge.textContent = disk + (calcMode === 'dedicated' ? ' TB' : ' GB');

      currentMatch = findCheapestMatchingPlan(plans, currentSpecs, calcMode);

      var isUsd = activeCurrency === 'USD';
      var isYearly = activeBilling === 'yearly';

      if (calcMode === 'dedicated') {
        var m = 9000 + Math.max(0, cpu - 4) * 1250 + Math.max(0, ram - 8) * 62.5 + Math.max(0, disk - 5) * 100;
        var inrDisp = Math.round(isYearly ? (m * 10) : m);
        var usdDisp = Math.round(isYearly ? ((m * 10) / 75) : (m / 75));
        var dedPriceStr = isUsd
          ? ('$ ' + usdDisp.toLocaleString('en-US'))
          : ('₹ ' + inrDisp.toLocaleString('en-IN'));
        currentDedPriceText = dedPriceStr + ' ' + (isYearly ? '/ year' : '/ month');

        if (summaryEl) summaryEl.classList.remove('is-custom');
        if (estimateLabelEl) estimateLabelEl.textContent = 'ESTIMATED DEDICATED SERVER COST';
        if (planNameEl) {
          planNameEl.hidden = true;
          planNameEl.style.display = 'none';
        }
        if (priceRowEl) {
          priceRowEl.hidden = false;
          priceRowEl.style.display = '';
        }
        renderCalcPrice(priceValEl, dedPriceStr);
        if (pricePeriodEl) pricePeriodEl.textContent = isYearly ? '/ year' : '/ month';
        if (deployBtnTextEl) deployBtnTextEl.textContent = 'START WITH THIS PLAN';
        return;
      }

      if (currentMatch) {
        if (summaryEl) summaryEl.classList.remove('is-custom');
        if (deployBtnTextEl) deployBtnTextEl.textContent = 'Start With This Plan';
        if (estimateLabelEl) estimateLabelEl.textContent = 'Recommended plan';
        if (planNameEl) {
          planNameEl.hidden = false;
          planNameEl.style.display = '';
          planNameEl.textContent = currentMatch.name;
        }
        if (includesEl) {
          includesEl.hidden = false;
          includesEl.style.display = '';
          includesEl.textContent = formatMatchedIncludes(currentMatch, calcMode);
        }
        if (priceRowEl) {
          priceRowEl.hidden = false;
          priceRowEl.style.display = '';
        }
        renderCalcPrice(priceValEl, formatMatchedPrice(currentMatch, calcMode, isUsd, isYearly));
        if (pricePeriodEl) pricePeriodEl.textContent = isYearly ? '/ year' : '/ month';
      } else if (calcMode === 'dedicated' && plans.length > 0) {
        var topPlan = plans[plans.length - 1];
        var extraCores = Math.max(0, currentSpecs.cpu - topPlan.cpuNum);
        var extraRam = Math.max(0, currentSpecs.ram - topPlan.ramNum);
        var extraBw = Math.max(0, currentSpecs.disk - topPlan.bwNum);
        var customInrMonthly = topPlan.price + extraCores * 583.33 + extraRam * 145.83 + extraBw * 233.33;
        var customUsdMonthly = topPlan.priceUsd + extraCores * 6.32 + extraRam * 1.58 + extraBw * 2.53;
        var customInr = isYearly ? customInrMonthly * 12 * 0.8 : customInrMonthly;
        var customUsd = isYearly ? customUsdMonthly * 12 * 0.8 : customUsdMonthly;
        if (summaryEl) summaryEl.classList.add('is-custom');
        if (estimateLabelEl) estimateLabelEl.textContent = 'Recommended plan';
        if (planNameEl) {
          planNameEl.hidden = false;
          planNameEl.style.display = '';
          planNameEl.textContent = 'Custom';
        }
        if (priceRowEl) {
          priceRowEl.hidden = false;
          priceRowEl.style.display = '';
        }
        renderCalcPrice(
          priceValEl,
          isUsd
            ? ('USD ' + Number(customUsd).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }))
            : ('INR ' + Math.round(customInr).toLocaleString('en-US'))
        );
        if (pricePeriodEl) pricePeriodEl.textContent = isYearly ? '/ year' : '/ month';
        if (includesEl) {
          includesEl.hidden = false;
          includesEl.style.display = '';
          includesEl.textContent = 'Includes ' + currentSpecs.cpu + ' cores, ' + currentSpecs.ram + ' GB RAM, ' + currentSpecs.disk + ' TB bandwidth and 2 free IPs.';
        }
        if (deployBtnTextEl) deployBtnTextEl.textContent = 'Start With This Plan';
      } else {
        if (summaryEl) summaryEl.classList.add('is-custom');
        if (estimateLabelEl) estimateLabelEl.textContent = 'CUSTOM CONFIGURATION REQUIRED';
        if (planNameEl) {
          planNameEl.hidden = false;
          planNameEl.style.display = '';
          planNameEl.textContent = 'Custom Windows Server Configuration Required';
        }
        if (priceRowEl) {
          priceRowEl.hidden = true;
          priceRowEl.style.display = 'none';
        }
        if (includesEl) {
          includesEl.hidden = false;
          includesEl.style.display = '';
          includesEl.textContent = 'Your requirements exceed our standard packages. Contact our team to discuss a suitable configuration.';
        }
        if (deployBtnTextEl) deployBtnTextEl.textContent = 'Start With This Plan';
      }
    };

    window.__updateVpsCalculator = updateVpsCalc;

    [cpuSlider, ramSlider, diskSlider].forEach(function (slider) {
      if (slider) {
        slider.addEventListener('input', updateVpsCalc);
      }
    });

    if (deployBtn) {
      deployBtn.addEventListener('click', function (e) {
        e.preventDefault();
        var isCustom = !currentMatch;
        var chosenPlan = isCustom ? 'Custom' : currentMatch.name;
        var cpuLabel = (calcMode === 'vps' || calcMode === 'cloud') ? 'vCPUs' : 'CPU Cores';
        var thirdLabel = calcMode === 'dedicated' ? 'Bandwidth' : 'Storage';
        var thirdValue = calcMode === 'dedicated' ? (currentSpecs.disk + ' TB') : (currentSpecs.disk + ' GB');

        var configText = calcMode === 'cloud'
          ? (currentSpecs.cpu + ' vCPUs, ' + currentSpecs.ram + ' GB RAM')
          : (calcMode === 'dedicated'
            ? (currentSpecs.cpu + ' cores, ' + currentSpecs.ram + ' GB RAM, ' + currentSpecs.disk + ' TB bandwidth')
            : (currentSpecs.cpu + ' vCPUs, ' + currentSpecs.ram + ' GB RAM, ' + currentSpecs.disk + ' GB disk'));

        var summaryLines = [
          'Selected Plan: ' + chosenPlan,
          cpuLabel + ': ' + currentSpecs.cpu,
          'RAM: ' + currentSpecs.ram + ' GB'
        ];
        if (calcMode !== 'cloud') {
          summaryLines.push(thirdLabel + ': ' + thirdValue);
        }
        if (isCustom) {
          summaryLines.push('Note: Custom Windows Server Configuration Required');
        }
        var orderMessage = summaryLines.join('\n');

        if (calcMode === 'dedicated') {
          var dedPeriod = activeBilling === 'yearly' ? 'Yearly' : 'Monthly';
          var dedCurr = activeCurrency === 'USD' ? 'USD' : 'INR';
          var params = new URLSearchParams();
          params.set('plan', 'Custom');
          params.set('currency', dedCurr);
          params.set('billing', dedPeriod);
          params.set('cpu', currentSpecs.cpu + ' cores');
          params.set('ram', currentSpecs.ram + ' GB');
          params.set('storage', 'RAID 1 mirrored storage');
          params.set('bandwidth', currentSpecs.disk + ' TB');
          params.set('ips', '2');
          params.set('raid', 'RAID 1 mirrored storage');
          window.location.href = '/contact?' + params.toString() + '#contact-enquiry';
          return;
        } else if (calcMode === 'cloud') {
          var resInput = document.getElementById('Enquiry_ResourcesNeeded');
          var cloudMsg = document.getElementById('Enquiry_Message');
          if (resInput) resInput.value = chosenPlan + ' (' + configText + ')';
          if (cloudMsg) cloudMsg.value = orderMessage;
        } else {
          var planSelect = document.getElementById('Enquiry_PlanOfInterest');
          var workloadInput = document.getElementById('Enquiry_WorkloadType');
          var notesInput = document.getElementById('Enquiry_Notes');
          if (planSelect) {
            for (var j = 0; j < planSelect.options.length; j++) {
              if (planSelect.options[j].value === chosenPlan || planSelect.options[j].text === chosenPlan) {
                planSelect.selectedIndex = j;
                break;
              }
            }
          }
          if (workloadInput) workloadInput.value = currentSpecs.ram + ' GB RAM';
          if (notesInput) notesInput.value = orderMessage;
        }

        var enquiryEl = document.getElementById('enquiry');
        if (enquiryEl && typeof enquiryEl.scrollIntoView === 'function') {
          enquiryEl.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
      });
    }

    updateVpsCalc();
  }

  document.querySelectorAll('[data-custom-quote-btn]').forEach(function (btn) {
    btn.addEventListener('click', function () {
      var resInput = document.getElementById('Enquiry_ResourcesNeeded');
      if (resInput) {
        if (!resInput.value.trim()) {
          var cpuEl = document.getElementById('calc-cpu-val');
          var ramEl = document.getElementById('calc-ram-val');
          var diskEl = document.getElementById('calc-disk-val');
          if (cpuEl && ramEl) {
            resInput.value = 'vCPU: ' + cpuEl.textContent + ', RAM: ' + ramEl.textContent + (diskEl ? ', Storage: ' + diskEl.textContent : '');
          } else {
            resInput.value = 'Custom cloud server sizes';
          }
        }
        setTimeout(function () {
          resInput.focus();
        }, 100);
      }
    });
  });
  // 11. Contact page autofill from Windows Dedicated pricing cards / calculator
  var contactEnquirySection = document.getElementById('contact-enquiry');
  if (contactEnquirySection && window.location.search) {
    var qs = new URLSearchParams(window.location.search);
    var qPlan = qs.get('plan');
    if (qPlan) {
      var contactPlanSelect = document.getElementById('Enquiry_Plan');
      if (contactPlanSelect) {
        for (var k = 0; k < contactPlanSelect.options.length; k++) {
          if (contactPlanSelect.options[k].value.toLowerCase() === qPlan.toLowerCase() ||
              contactPlanSelect.options[k].text.toLowerCase() === qPlan.toLowerCase()) {
            contactPlanSelect.selectedIndex = k;
            break;
          }
        }
      }
      var contactMsgEl = document.getElementById('Enquiry_Message');
      if (contactMsgEl) {
        var qPrice = qs.get('price');
        var qCurr = qs.get('currency') || 'INR';
        var qBilling = qs.get('billing') || 'Monthly';
        var qCpu = qs.get('cpu') || '';
        var qRam = qs.get('ram') || '';
        var qStorage = qs.get('storage') || '';
        var qBw = qs.get('bandwidth') || '';
        var qIps = qs.get('ips') || '2';
        var qRaid = qs.get('raid') || 'RAID 1 mirrored storage';
        var priceLine = (qPlan.toLowerCase() === 'custom' || !qPrice)
          ? 'Custom quotation required.'
          : qPrice;
        contactMsgEl.value = [
          'Selected Windows Dedicated Plan: ' + qPlan,
          '',
          'Displayed Price: ' + priceLine,
          '',
          'Currency: ' + qCurr,
          '',
          'Billing Period: ' + qBilling,
          '',
          'Server Configuration:',
          '- CPU and cores: ' + qCpu,
          '- RAM: ' + qRam,
          '- Storage: ' + qStorage,
          '- Bandwidth: ' + qBw,
          '- IP Addresses: ' + qIps,
          '- RAID / Storage configuration: ' + qRaid
        ].join('\n');
      }
      setTimeout(function () {
        if (typeof contactEnquirySection.scrollIntoView === 'function') {
          contactEnquirySection.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
      }, 100);
    }
  }
})();
