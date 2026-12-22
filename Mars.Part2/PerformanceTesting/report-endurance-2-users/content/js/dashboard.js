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
    createTable($("#statisticsTable"), {"supportsControllersDiscrimination": true, "overall": {"data": ["Total", 2640, 0, 0.0, 8.776515151515175, 1, 77, 4.0, 19.0, 25.0, 69.0, 4.375373937024448, 3.1095281613941204, 2.304218589704281], "isController": false}, "titles": ["Label", "#Samples", "FAIL", "Error %", "Average", "Min", "Max", "Median", "90th pct", "95th pct", "99th pct", "Transactions/s", "Received", "Sent"], "items": [{"data": ["A9 - Add Education", 120, 0, 0.0, 2.9416666666666664, 2, 5, 3.0, 4.0, 4.0, 4.789999999999992, 0.19896636970935988, 0.04022074075179443, 0.12824004297673586], "isController": false}, {"data": ["A5 - Delete Language", 120, 0, 0.0, 3.108333333333334, 2, 5, 3.0, 4.0, 4.0, 5.0, 0.1989650501309024, 0.037888852319849585, 0.1043400702346627], "isController": false}, {"data": ["A19 – Search by Category", 120, 0, 0.0, 16.949999999999996, 13, 27, 16.0, 20.0, 22.0, 26.369999999999976, 0.19896109150054797, 1.438776252501521, 0.13270549364733814], "isController": false}, {"data": ["A15 - Create Share Skill Listing", 120, 0, 0.0, 11.883333333333336, 4, 26, 12.0, 17.0, 20.94999999999999, 25.159999999999968, 0.1989624110264968, 0.04352302741204618, 0.19255053645240072], "isController": false}, {"data": ["A11 - Add Certification.", 120, 0, 0.0, 2.9666666666666663, 2, 5, 3.0, 4.0, 4.0, 5.0, 0.19896735940468965, 0.04022094081715894, 0.11891408589420904], "isController": false}, {"data": ["Open Mars Home", 120, 0, 0.0, 17.700000000000006, 3, 28, 20.0, 21.0, 21.0, 26.739999999999952, 0.19894690770189793, 0.38157395188137455, 0.0235083748358688], "isController": false}, {"data": ["A20 - Verify Signed-Out State", 120, 0, 0.0, 1.2166666666666663, 1, 2, 1.0, 2.0, 2.0, 2.0, 0.19896768930532088, 0.02487096116316511, 0.029728570765345796], "isController": false}, {"data": ["Get Mars Profile Details", 120, 0, 0.0, 18.208333333333325, 10, 28, 18.0, 24.0, 25.0, 28.0, 0.1989587823722519, 0.32515383037105816, 0.0878216500315018], "isController": false}, {"data": ["A17b – Re-enable Listing", 120, 0, 0.0, 4.758333333333335, 3, 39, 4.0, 6.0, 6.0, 33.7499999999998, 0.1989650501309024, 0.03672304147923883, 0.10161984493990427], "isController": false}, {"data": ["Sign in to Mars", 120, 0, 0.0, 64.64166666666671, 51, 77, 65.5, 70.9, 72.0, 76.78999999999999, 0.1989386622369658, 0.09558381037166715, 0.058477087239576855], "isController": false}, {"data": ["A3 - Add Language", 120, 0, 0.0, 2.9833333333333343, 2, 5, 3.0, 4.0, 4.0, 4.789999999999992, 0.19896439034823743, 0.04022034062703627, 0.10472832656025387], "isController": false}, {"data": ["A16 - View Listing", 120, 0, 0.0, 3.691666666666667, 3, 6, 4.0, 5.0, 5.0, 5.789999999999992, 0.19896472023902295, 0.19913797239613215, 0.09734504378881885], "isController": false}, {"data": ["A8 - Delete Skill", 120, 0, 0.0, 3.0499999999999994, 2, 4, 3.0, 4.0, 4.0, 4.0, 0.19896636970935988, 0.03769480051134357, 0.11813628201493244], "isController": false}, {"data": ["A18 – Delete Listing", 120, 0, 0.0, 5.524999999999998, 4, 9, 5.0, 7.0, 8.0, 9.0, 0.19896472023902295, 0.0409976132523768, 0.10278548535785463], "isController": false}, {"data": ["A7 - Update Skill", 120, 0, 0.0, 4.891666666666669, 4, 8, 5.0, 6.0, 6.0, 7.789999999999992, 0.1989650501309024, 0.040220474001071094, 0.11813549851522331], "isController": false}, {"data": ["A4 - Update Language", 120, 0, 0.0, 5.283333333333332, 4, 7, 5.0, 6.0, 7.0, 7.0, 0.19896373056994818, 0.04177461139896373, 0.11424870466321244], "isController": false}, {"data": ["A17a – Disable Listing", 120, 0, 0.0, 4.458333333333333, 3, 8, 4.0, 5.0, 6.0, 7.579999999999984, 0.19896472023902295, 0.036917282075599966, 0.10161967645020412], "isController": false}, {"data": ["A6 - Add Skill", 120, 0, 0.0, 2.741666666666666, 2, 4, 3.0, 3.9000000000000057, 4.0, 4.0, 0.19896538002387584, 0.040220540688420216, 0.1117237241345006], "isController": false}, {"data": ["A13 - Update Description", 120, 0, 0.0, 4.658333333333333, 3, 43, 4.0, 6.0, 6.0, 35.64999999999972, 0.19896768930532088, 0.042746964499190035, 0.1126965427705919], "isController": false}, {"data": ["A14 - Delete Education", 120, 0, 0.0, 3.2000000000000006, 2, 5, 3.0, 4.0, 5.0, 5.0, 0.19896735940468965, 0.04235828549826401, 0.10453558531222952], "isController": false}, {"data": ["A12 - Delete Certification", 120, 0, 0.0, 3.1416666666666666, 2, 6, 3.0, 4.0, 4.0, 5.789999999999992, 0.19896768930532088, 0.04158113819466667, 0.10531297617527725], "isController": false}, {"data": ["A10 - Update Education", 120, 0, 0.0, 5.083333333333336, 4, 8, 5.0, 6.900000000000006, 7.0, 8.0, 0.19896636970935988, 0.042358074801406694, 0.13601216679350775], "isController": false}]}, function(index, item){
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
    createTable($("#top5ErrorsBySamplerTable"), {"supportsControllersDiscrimination": false, "overall": {"data": ["Total", 2640, 0, "", "", "", "", "", "", "", "", "", ""], "isController": false}, "titles": ["Sample", "#Samples", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors"], "items": [{"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}]}, function(index, item){
        return item;
    }, [[0, 0]], 0);

});
