$(function () {
    "use strict";

    if (typeof Chart === "undefined") {
        console.warn("Chart.js not loaded — dashboard charts skipped.");
        return;
    }

    const monthNames = ["January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"];

    const paymentColors = ["#1d5b86", "#5e60ce", "#c9760f", "#21808d", "#8a4fb0", "#c0504d"];

    const charts = {};

    // ---- Theme helpers -------------------------------------------------
    function cssVar(name) {
        return getComputedStyle(document.documentElement).getPropertyValue(name).trim();
    }
    function themeColors() {
        return {
            primary: cssVar("--primary") || "#1d5b86",
            primaryStrong: cssVar("--primary-strong") || "#103c5c",
            text: cssVar("--text") || "#1f2733",
            muted: cssVar("--text-muted") || "#6b7482",
            surface: cssVar("--surface") || "#ffffff"
        };
    }
    function hexToRgba(hex, alpha) {
        hex = (hex || "").replace("#", "");
        if (hex.length === 3) hex = hex.split("").map((x) => x + x).join("");
        if (hex.length !== 6) return "rgba(29,91,134," + alpha + ")";
        const r = parseInt(hex.slice(0, 2), 16);
        const g = parseInt(hex.slice(2, 4), 16);
        const b = parseInt(hex.slice(4, 6), 16);
        return `rgba(${r},${g},${b},${alpha})`;
    }
    const money = (n) => "Rs " + Number(n || 0).toLocaleString("en-IN", { maximumFractionDigits: 2 });
    const number = (n) => Number(n || 0).toLocaleString("en-IN");

    // ---- Generic AJAX GET helper (plain $.ajax — no dependency on a custom wrapper) ----
    function apiGet(path, params) {
        return $.ajax({
            url: getBaseUrl() + path,
            method: "GET",
            data: params,
            dataType: "json"
        });
    }

    // ---- Filter state ----------------------------------------------------
    function getFilters() {
        const cfg = window.dashboardConfig || {};
        const fromDate = $("#fromDateFilter").val();
        const toDate = $("#toDateFilter").val();

        return {
            branchId: cfg.branchId,
            fromDate: fromDate,
            toDate: toDate,
            trendYear: toDate ? new Date(toDate).getFullYear() : new Date().getFullYear()
        };
    }

    function validateFilters(filters) {
        if (!filters.fromDate || !filters.toDate) {
            if (typeof toastr !== "undefined") toastr.warning("Please select both from and to dates.");
            return false;
        }
        if (new Date(filters.fromDate) > new Date(filters.toDate)) {
            if (typeof toastr !== "undefined") toastr.warning("From date cannot be after to date.");
            return false;
        }
        return true;
    }

    // ---- Stat cards --------------------------------------------------
    function loadStatCards(filters) {
        apiGet("Dashboard/GetStatCards", { branchId: filters.branchId, fromDate: filters.fromDate, toDate: filters.toDate })
            .done(function (res) {
                if (!res.success || !res.data) return renderStatCardsError();
                renderStatCards(res.data);
            })
            .fail(renderStatCardsError);
    }

    function renderStatCards(d) {
        $("#statSalesValue").text(money(d.totalSales));
        $("#statOrdersValue").text(number(d.orderCount));

        renderTrend("#statSalesTrend", d.salesTrendPct);
        renderTrend("#statOrdersTrend", d.ordersTrendPct);
    }

    function renderCashCreditCards(d) {
        $("#statCreditTotalValue").text(money(d[0].creditTotal));
        $("#statCashTotalValue").text(money(d[0].cashTotal));
    }

    function renderStaffCount(d) {
        $("#statMemberValue").text(d);
    }

    function loadCashCreditTotal(filters) {
        apiGet("Dashboard/GetCashCreditTotal", { branchId: filters.branchId, fromDate: filters.fromDate, toDate: filters.toDate })
            .done(function (res) {
                if (!res.success || !res.data) return renderStatCardsError();
                renderCashCreditCards(res.data);
            })
            .fail(renderStatCardsError);
    }


    function loadStaffCount(filters) {
        apiGet("Dashboard/GetStaffCount", { BranchId: filters.branchId })
            .done(function (res) {
                if (!res.success || !res.data) return renderStaffCount();
                renderStaffCount(res.data);
            })
            .fail(renderStatCardsError);
    }

    function renderTrend(selector, pct) {
        const $el = $(selector);
        if (pct === null || pct === undefined) {
            $el.attr("class", "stat-trend muted").html("No prior period data");
            return;
        }
        const rounded = Math.abs(pct).toFixed(1);
        if (pct > 0) {
            $el.attr("class", "stat-trend up").html(`<i class="bi bi-arrow-up-right"></i> ${rounded}% vs previous period`);
        } else if (pct < 0) {
            $el.attr("class", "stat-trend down").html(`<i class="bi bi-arrow-down-right"></i> ${rounded}% vs previous period`);
        } else {
            $el.attr("class", "stat-trend muted").html("No change vs previous period");
        }
    }

    function renderStatCardsError() {
        $("#statSalesValue, #statOrdersValue").text("—");
    }

    // ---- Running tables / order & item summary ---------------------------
    function loadTableSummary(filters) {
        apiGet("Dashboard/GetCurrentOrderandTableSummary", { branchId: filters.branchId, fromDate: filters.fromDate, toDate: filters.toDate })
            .done(function (res) {
                if (!res.success || !res.data) return renderTableSummaryError();
                renderTableSummary(res.data);
            })
            .fail(renderTableSummaryError);
    }

    function renderTableSummary(d) {
        $("#statRunningTablesCountValue").text(number(d.runningTablesCount));
        $("#statRunningTablesAmountValue").text(money(d.runningTablesAmount));
        $("#statRunningTablesPaxValue").text(number(d.runningTablesPax));
        $("#statOpenTablesCountValue").text(number(d.openTablesCount));
        $("#statServedItemsCountValue").text(number(d.servedItemsCount));
        $("#statCancelledItemsCountValue").text(number(d.cancelledItemsCount));
        $("#statComplimentaryItemsCountValue").text(number(d.complimentaryItemsCount));
    }

    function renderTableSummaryError() {
        $("#statRunningTablesCountValue, #statRunningTablesAmountValue, #statRunningTablesPaxValue, " +
            "#statOpenTablesCountValue, #statServedItemsCountValue, #statCancelledItemsCountValue, " +
            "#statComplimentaryItemsCountValue").text("—");
    }

    // ---- Monthly sales trend + orders by month --------------------------
    function loadMonthlyTrend(filters) {
        $("#trendYearBadge, #ordersYearBadge").text(filters.trendYear);

        apiGet("Dashboard/GetMonthlySalesTrend", { branchId: filters.branchId, year: filters.trendYear })
            .done(function (res) {
                if (!res.success || !res.data) return;
                buildSalesTrend(res.data);
                buildOrdersByMonth(res.data);
            })
            .fail(function () {
                showChartError("salesTrendChart");
                showChartError("ordersByMonthChart");
            });
    }

    function buildSalesTrend(rows) {
        const el = document.getElementById("salesTrendChart");
        if (!el) return;
        if (charts.salesTrend) charts.salesTrend.destroy();

        const c = themeColors();
        const ctx = el.getContext("2d");
        const grad = ctx.createLinearGradient(0, 0, 0, 260);
        grad.addColorStop(0, hexToRgba(c.primary, 0.28));
        grad.addColorStop(1, hexToRgba(c.primary, 0.0));

        charts.salesTrend = new Chart(ctx, {
            type: "line",
            data: {
                labels: rows.map((r) => monthNames[r.monthNo - 1].slice(0, 3)),
                datasets: [{
                    label: "Sales",
                    data: rows.map((r) => r.totalSales),
                    borderColor: c.primary,
                    backgroundColor: grad,
                    borderWidth: 2.5,
                    fill: true,
                    tension: 0.4,
                    pointRadius: 0,
                    pointHoverRadius: 5,
                    pointHoverBackgroundColor: c.primary,
                    pointHoverBorderColor: c.surface,
                    pointHoverBorderWidth: 2
                }]
            },
            options: baseOptions(c, { tooltipLabel: (v) => money(v) })
        });
    }

    function buildOrdersByMonth(rows) {
        const el = document.getElementById("ordersByMonthChart");
        if (!el) return;
        if (charts.ordersByMonth) charts.ordersByMonth.destroy();

        const c = themeColors();
        charts.ordersByMonth = new Chart(el, {
            type: "bar",
            data: {
                labels: rows.map((r) => monthNames[r.monthNo - 1].slice(0, 3)),
                datasets: [{
                    label: "Orders",
                    data: rows.map((r) => r.orderCount),
                    backgroundColor: hexToRgba(c.primary, 0.85),
                    hoverBackgroundColor: c.primaryStrong,
                    borderRadius: 6,
                    maxBarThickness: 26
                }]
            },
            options: baseOptions(c, { tooltipLabel: (v) => number(v) + " orders" })
        });
    }

    function baseOptions(c, opts) {
        opts = opts || {};
        return {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: { display: false },
                tooltip: {
                    backgroundColor: c.text,
                    padding: 10,
                    cornerRadius: 8,
                    titleColor: "#fff",
                    bodyColor: "#fff",
                    callbacks: opts.tooltipLabel ? { label: (ctx) => " " + opts.tooltipLabel(ctx.parsed.y) } : undefined
                }
            },
            scales: {
                x: { grid: { display: false }, border: { display: false }, ticks: { color: c.muted, font: { size: 11 } } },
                y: { beginAtZero: true, grid: { color: hexToRgba(c.muted, 0.14), drawBorder: false }, border: { display: false }, ticks: { color: c.muted, font: { size: 11 } } }
            }
        };
    }

    function showChartError(canvasId) {
        const $el = $("#" + canvasId);
        if ($el.length) {
            $el.parent().html('<p style="text-align:center; color:var(--text-muted); padding-top:100px;">Unable to load chart</p>');
        }
    }

    // ---- Top selling items -----------------------------------------------
    function loadTopItems(filters) {
        apiGet("Dashboard/GetTopSellingItems", { branchId: filters.branchId, fromDate: filters.fromDate, toDate: filters.toDate, topN: 5 })
            .done(function (res) {
                if (!res.success) return renderListError("topItemsList");
                renderRankList("topItemsList", res.data, (r) => r.itemName, (r) => r.totalRevenue, "rank-bar");
            })
            .fail(() => renderListError("topItemsList"));
    }

    // ---- Sales by category -----------------------------------------------
    function loadCategory(filters) {
        apiGet("Dashboard/GetSalesByCategory", { branchId: filters.branchId, fromDate: filters.fromDate, toDate: filters.toDate, topN: 5 })
            .done(function (res) {
                if (!res.success) return renderListError("categoryList");
                renderRankList("categoryList", res.data, (r) => r.categoryName, (r) => r.totalRevenue, "rank-bar rank-bar--alt");
            })
            .fail(() => renderListError("categoryList"));
    }

    function renderRankList(elId, rows, nameFn, valueFn, barClass) {
        const $ul = $("#" + elId);
        if (!rows || !rows.length) {
            $ul.html('<li class="rank-empty">No data for this period</li>');
            return;
        }
        const max = Math.max(...rows.map(valueFn), 1);
        const html = rows.map((r) => {
            const val = valueFn(r);
            const pct = Math.round((val / max) * 100);
            return `<li>
                <span class="rank-name">${nameFn(r)}</span>
                <span class="${barClass}"><span style="width:${pct}%"></span></span>
                <span class="rank-value">${money(val)}</span>
            </li>`;
        }).join("");
        $ul.html(html);
    }

    function renderListError(elId) {
        $("#" + elId).html('<li class="rank-empty">Unable to load</li>');
    }

    // ---- Payment method donut ----------------------------------------------
    function loadPaymentMethod(filters) {
        apiGet("Dashboard/GetSalesByPaymentMethod", { branchId: filters.branchId, fromDate: filters.fromDate, toDate: filters.toDate })
            .done(function (res) {
                if (!res.success || !res.data || !res.data.length) return renderListError("paymentLegend");
                buildPaymentMethod(res.data);
            })
            .fail(() => showChartError("paymentMethodChart"));
    }

    function buildPaymentMethod(rows) {
        const el = document.getElementById("paymentMethodChart");
        if (!el) return;
        if (charts.payment) charts.payment.destroy();

        const c = themeColors();
        const labels = rows.map((r) => r.paymentMethod);
        const values = rows.map((r) => r.totalAmount);
        const colors = labels.map((_, i) => paymentColors[i % paymentColors.length]);

        charts.payment = new Chart(el, {
            type: "doughnut",
            data: { labels, datasets: [{ data: values, backgroundColor: colors, borderColor: c.surface, borderWidth: 3, hoverOffset: 6 }] },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: "62%",
                plugins: {
                    legend: { display: false },
                    tooltip: { callbacks: { label: (ctx) => " " + ctx.label + ": " + money(ctx.parsed) } }
                }
            }
        });

        const legendHtml = labels.map((label, i) =>
            `<li><span class="dot" style="background:${colors[i]}"></span>${label} <span class="legend-val">${money(values[i])}</span></li>`
        ).join("");
        $("#paymentLegend").html(legendHtml);
    }

    // ---- Orchestration -----------------------------------------------------
    function loadAll() {
        const filters = getFilters();
        if (!validateFilters(filters)) return;

        loadStatCards(filters);
        loadMonthlyTrend(filters);
        loadTopItems(filters);
        loadPaymentMethod(filters);
        loadCategory(filters);
        loadCashCreditTotal(filters);
        loadTableSummary(filters);
        loadStaffCount(filters);
    }

    function init() {
        loadAll(); // initial load using server-rendered default dates (today - 30 to today)

        $("#applyFilterBtn").on("click", loadAll);

        $("#themeToggle").on("click", function () {
            setTimeout(loadAll, 60); // re-fetch to rebuild charts with new theme colors
        });
    }

    init();
});