/*
   Licensed to the Apache Software Foundation (ASF) under one or more
   contributor license agreements.  See the NOTICE file distributed with
   this work for additional information regarding copyright ownership.
   The ASF licenses this file to You under the Apache License, Version 2.0
   (the "License"); you may not use this file except in compliance with
   the License.  You may obtain a copy of the License at

       http://www.apache.org/licenses/LICENSE-2.0

   Unless required by applicable law or agreed to in writing, software
   distributed under the License is distributed on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   See the License for the specific language governing permissions and
   limitations under the License.
*/
var showControllersOnly = false;
var seriesFilter = "";
var filtersOnlySampleSeries = true;

/*
 * Add header in statistics table to group metrics by category
 * format
 *
 */
function summaryTableHeader(header) {
    var newRow = header.insertRow(-1);
    newRow.className = "tablesorter-no-sort";
    var cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 1;
    cell.innerHTML = "Requests";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 3;
    cell.innerHTML = "Executions";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 7;
    cell.innerHTML = "Response Times (ms)";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 1;
    cell.innerHTML = "Throughput";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 2;
    cell.innerHTML = "Network (KB/sec)";
    newRow.appendChild(cell);
}

/*
 * Populates the table identified by id parameter with the specified data and
 * format
 *
 */
function createTable(table, info, formatter, defaultSorts, seriesIndex, headerCreator) {
    var tableRef = table[0];

    // Create header and populate it with data.titles array
    var header = tableRef.createTHead();

    // Call callback is available
    if(headerCreator) {
        headerCreator(header);
    }

    var newRow = header.insertRow(-1);
    for (var index = 0; index < info.titles.length; index++) {
        var cell = document.createElement('th');
        cell.innerHTML = info.titles[index];
        newRow.appendChild(cell);
    }

    var tBody;

    // Create overall body if defined
    if(info.overall){
        tBody = document.createElement('tbody');
        tBody.className = "tablesorter-no-sort";
        tableRef.appendChild(tBody);
        var newRow = tBody.insertRow(-1);
        var data = info.overall.data;
        for(var index=0;index < data.length; index++){
            var cell = newRow.insertCell(-1);
            cell.innerHTML = formatter ? formatter(index, data[index]): data[index];
        }
    }

    // Create regular body
    tBody = document.createElement('tbody');
    tableRef.appendChild(tBody);

    var regexp;
    if(seriesFilter) {
        regexp = new RegExp(seriesFilter, 'i');
    }
    // Populate body with data.items array
    for(var index=0; index < info.items.length; index++){
        var item = info.items[index];
        if((!regexp || filtersOnlySampleSeries && !info.supportsControllersDiscrimination || regexp.test(item.data[seriesIndex]))
                &&
                (!showControllersOnly || !info.supportsControllersDiscrimination || item.isController)){
            if(item.data.length > 0) {
                var newRow = tBody.insertRow(-1);
                for(var col=0; col < item.data.length; col++){
                    var cell = newRow.insertCell(-1);
                    cell.innerHTML = formatter ? formatter(col, item.data[col]) : item.data[col];
                }
            }
        }
    }

    // Add support of columns sort
    table.tablesorter({sortList : defaultSorts});
}

$(document).ready(function() {

    // Customize table sorter default options
    $.extend( $.tablesorter.defaults, {
        theme: 'blue',
        cssInfoBlock: "tablesorter-no-sort",
        widthFixed: true,
        widgets: ['zebra']
    });

    var data = {"OkPercent": 100.0, "KoPercent": 0.0};
    var dataset = [
        {
            "label" : "FAIL",
            "data" : data.KoPercent,
            "color" : "#FF6347"
        },
        {
            "label" : "PASS",
            "data" : data.OkPercent,
            "color" : "#9ACD32"
        }];
    $.plot($("#flot-requests-summary"), dataset, {
        series : {
            pie : {
                show : true,
                radius : 1,
                label : {
                    show : true,
                    radius : 3 / 4,
                    formatter : function(label, series) {
                        return '<div style="font-size:8pt;text-align:center;padding:2px;color:white;">'
                            + label
                            + '<br/>'
                            + Math.round10(series.percent, -2)
                            + '%</div>';
                    },
                    background : {
                        opacity : 0.5,
                        color : '#000'
                    }
                }
            }
        },
        legend : {
            show : true
        }
    });

    // Creates APDEX table
    createTable($("#apdexTable"), {"supportsControllersDiscrimination": true, "overall": {"data": [1.0, 500, 1500, "Total"], "isController": false}, "titles": ["Apdex", "T (Toleration threshold)", "F (Frustration threshold)", "Label"], "items": [{"data": [1.0, 500, 1500, "A9 - Add Education"], "isController": false}, {"data": [1.0, 500, 1500, "A5 - Delete Language"], "isController": false}, {"data": [1.0, 500, 1500, "A19 – Search by Category"], "isController": false}, {"data": [1.0, 500, 1500, "A15 - Create Share Skill Listing"], "isController": false}, {"data": [1.0, 500, 1500, "A11 - Add Certification."], "isController": false}, {"data": [1.0, 500, 1500, "Open Mars Home"], "isController": false}, {"data": [1.0, 500, 1500, "A20 - Verify Signed-Out State"], "isController": false}, {"data": [1.0, 500, 1500, "Get Mars Profile Details"], "isController": false}, {"data": [1.0, 500, 1500, "A17b – Re-enable Listing"], "isController": false}, {"data": [1.0, 500, 1500, "Sign in to Mars"], "isController": false}, {"data": [1.0, 500, 1500, "A3 - Add Language"], "isController": false}, {"data": [1.0, 500, 1500, "A16 - View Listing"], "isController": false}, {"data": [1.0, 500, 1500, "A8 - Delete Skill"], "isController": false}, {"data": [1.0, 500, 1500, "A18 – Delete Listing"], "isController": false}, {"data": [1.0, 500, 1500, "A7 - Update Skill"], "isController": false}, {"data": [1.0, 500, 1500, "A4 - Update Language"], "isController": false}, {"data": [1.0, 500, 1500, "A17a – Disable Listing"], "isController": false}, {"data": [1.0, 500, 1500, "A6 - Add Skill"], "isController": false}, {"data": [1.0, 500, 1500, "A13 - Update Description"], "isController": false}, {"data": [1.0, 500, 1500, "A14 - Delete Education"], "isController": false}, {"data": [1.0, 500, 1500, "A12 - Delete Certification"], "isController": false}, {"data": [1.0, 500, 1500, "A10 - Update Education"], "isController": false}]}, function(index, item){
        switch(index){
            case 0:
                item = item.toFixed(3);
                break;
            case 1:
            case 2:
                item = formatDuration(item);
                break;
        }
        return item;
    }, [[0, 0]], 3);

    // Create statistics table
    createTable($("#statisticsTable"), {"supportsControllersDiscrimination": true, "overall": {"data": ["Total", 110, 0, 0.0, 9.409090909090908, 1, 69, 5.0, 17.900000000000006, 47.19999999999982, 68.67, 64.28988895382817, 43.9692842270602, 33.86120598334307], "isController": false}, "titles": ["Label", "#Samples", "FAIL", "Error %", "Average", "Min", "Max", "Median", "90th pct", "95th pct", "99th pct", "Transactions/s", "Received", "Sent"], "items": [{"data": ["A9 - Add Education", 5, 0, 0.0, 4.4, 4, 5, 4.0, 5.0, 5.0, 5.0, 3.4554250172771255, 0.6985087681409813, 2.227129405666897], "isController": false}, {"data": ["A5 - Delete Language", 5, 0, 0.0, 4.4, 4, 5, 4.0, 5.0, 5.0, 5.0, 3.4554250172771255, 0.658015506219765, 1.8120734709744297], "isController": false}, {"data": ["A19 – Search by Category", 5, 0, 0.0, 22.0, 16, 40, 18.0, 40.0, 40.0, 40.0, 3.5285815102328866, 25.516744221947775, 2.3535363002822867], "isController": false}, {"data": ["A15 - Create Share Skill Listing", 5, 0, 0.0, 12.2, 7, 32, 7.0, 32.0, 32.0, 32.0, 3.457814661134163, 0.7563969571230982, 3.3463811808437067], "isController": false}, {"data": ["A11 - Add Certification.", 5, 0, 0.0, 4.0, 4, 4, 4.0, 4.0, 4.0, 4.0, 3.457814661134163, 0.6989918309128631, 2.0665845435684647], "isController": false}, {"data": ["Open Mars Home", 5, 0, 0.0, 9.0, 4, 28, 4.0, 28.0, 28.0, 28.0, 3.291639236339697, 6.313261191573404, 0.38895346445029627], "isController": false}, {"data": ["A20 - Verify Signed-Out State", 5, 0, 0.0, 1.8, 1, 3, 2.0, 3.0, 3.0, 3.0, 3.631082062454612, 0.4538852578068264, 0.5425347222222222], "isController": false}, {"data": ["Get Mars Profile Details", 5, 0, 0.0, 14.6, 13, 17, 14.0, 17.0, 17.0, 17.0, 3.4036759700476513, 3.563223281143635, 1.502403846153846], "isController": false}, {"data": ["A17b – Re-enable Listing", 5, 0, 0.0, 5.8, 5, 7, 6.0, 7.0, 7.0, 7.0, 3.5511363636363633, 0.6554343483664773, 1.8137151544744319], "isController": false}, {"data": ["Sign in to Mars", 5, 0, 0.0, 62.6, 56, 69, 65.0, 69.0, 69.0, 69.0, 3.238341968911917, 1.5559221178756477, 0.9563228626943004], "isController": false}, {"data": ["A3 - Add Language", 5, 0, 0.0, 5.6, 3, 10, 5.0, 10.0, 10.0, 10.0, 3.43878954607978, 0.6951459336313618, 1.8100659817744154], "isController": false}, {"data": ["A16 - View Listing", 5, 0, 0.0, 6.6, 4, 13, 5.0, 13.0, 13.0, 13.0, 3.5236081747709656, 3.52567278893587, 1.7239528276955602], "isController": false}, {"data": ["A8 - Delete Skill", 5, 0, 0.0, 4.4, 4, 5, 4.0, 5.0, 5.0, 5.0, 3.4554250172771255, 0.6546410677263304, 2.051658604008293], "isController": false}, {"data": ["A18 – Delete Listing", 5, 0, 0.0, 6.6, 6, 8, 6.0, 8.0, 8.0, 8.0, 3.5511363636363633, 0.7317282936789773, 1.8345225941051138], "isController": false}, {"data": ["A7 - Update Skill", 5, 0, 0.0, 6.0, 5, 7, 6.0, 7.0, 7.0, 7.0, 3.453038674033149, 0.6980263725828729, 2.0502417127071824], "isController": false}, {"data": ["A4 - Update Language", 5, 0, 0.0, 7.2, 6, 8, 7.0, 8.0, 8.0, 8.0, 3.4482758620689653, 0.7240032327586207, 1.980064655172414], "isController": false}, {"data": ["A17a – Disable Listing", 5, 0, 0.0, 6.2, 5, 9, 6.0, 9.0, 9.0, 9.0, 3.543586109142452, 0.657501328844791, 1.8098589209780298], "isController": false}, {"data": ["A6 - Add Skill", 5, 0, 0.0, 4.4, 3, 6, 4.0, 6.0, 6.0, 6.0, 3.4602076124567476, 0.699475562283737, 1.9429876730103806], "isController": false}, {"data": ["A13 - Update Description", 5, 0, 0.0, 4.4, 3, 6, 4.0, 6.0, 6.0, 6.0, 3.4626038781163433, 0.7398610630193906, 1.9612404778393353], "isController": false}, {"data": ["A14 - Delete Education", 5, 0, 0.0, 3.8, 3, 4, 4.0, 4.0, 4.0, 4.0, 3.457814661134163, 0.7361363243430152, 1.8167034059474412], "isController": false}, {"data": ["A12 - Delete Certification", 5, 0, 0.0, 4.2, 3, 5, 4.0, 5.0, 5.0, 5.0, 3.4554250172771255, 0.7221298375950241, 1.8289456634416033], "isController": false}, {"data": ["A10 - Update Education", 5, 0, 0.0, 6.8, 6, 8, 6.0, 8.0, 8.0, 8.0, 3.450655624568668, 0.7346122325741891, 2.3588466183574877], "isController": false}]}, function(index, item){
        switch(index){
            // Errors pct
            case 3:
                item = item.toFixed(2) + '%';
                break;
            // Mean
            case 4:
            // Mean
            case 7:
            // Median
            case 8:
            // Percentile 1
            case 9:
            // Percentile 2
            case 10:
            // Percentile 3
            case 11:
            // Throughput
            case 12:
            // Kbytes/s
            case 13:
            // Sent Kbytes/s
                item = item.toFixed(2);
                break;
        }
        return item;
    }, [[0, 0]], 0, summaryTableHeader);

    // Create error table
    createTable($("#errorsTable"), {"supportsControllersDiscrimination": false, "titles": ["Type of error", "Number of errors", "% in errors", "% in all samples"], "items": []}, function(index, item){
        switch(index){
            case 2:
            case 3:
                item = item.toFixed(2) + '%';
                break;
        }
        return item;
    }, [[1, 1]]);

        // Create top5 errors by sampler
    createTable($("#top5ErrorsBySamplerTable"), {"supportsControllersDiscrimination": false, "overall": {"data": ["Total", 110, 0, "", "", "", "", "", "", "", "", "", ""], "isController": false}, "titles": ["Sample", "#Samples", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors"], "items": [{"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}]}, function(index, item){
        return item;
    }, [[0, 0]], 0);

});
