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
    createTable($("#statisticsTable"), {"supportsControllersDiscrimination": true, "overall": {"data": ["Total", 44, 0, 0.0, 9.818181818181817, 1, 62, 6.0, 23.0, 48.75, 62.0, 38.903625110521666, 27.648548021662247, 20.487953138815207], "isController": false}, "titles": ["Label", "#Samples", "FAIL", "Error %", "Average", "Min", "Max", "Median", "90th pct", "95th pct", "99th pct", "Transactions/s", "Received", "Sent"], "items": [{"data": ["A9 - Add Education", 2, 0, 0.0, 4.0, 4, 4, 4.0, 4.0, 4.0, 4.0, 2.2962112514351323, 0.4641755166475316, 1.47997990815155], "isController": false}, {"data": ["A5 - Delete Language", 2, 0, 0.0, 3.5, 3, 4, 3.5, 4.0, 4.0, 4.0, 2.293577981651376, 0.43676533830275227, 1.2027845470183487], "isController": false}, {"data": ["A19 – Search by Category", 2, 0, 0.0, 19.5, 18, 21, 19.5, 21.0, 21.0, 21.0, 2.2753128555176336, 16.453800483503983, 1.517615898748578], "isController": false}, {"data": ["A15 - Create Share Skill Listing", 2, 0, 0.0, 9.5, 8, 11, 9.5, 11.0, 11.0, 11.0, 2.280501710376283, 0.49885974914481185, 2.207008979475485], "isController": false}, {"data": ["A11 - Add Certification.", 2, 0, 0.0, 5.0, 4, 6, 5.0, 6.0, 6.0, 6.0, 2.2909507445589923, 0.4631121134020619, 1.369201030927835], "isController": false}, {"data": ["Open Mars Home", 2, 0, 0.0, 19.5, 9, 30, 19.5, 30.0, 30.0, 30.0, 2.1598272138228944, 4.142481101511879, 0.2552139578833693], "isController": false}, {"data": ["A20 - Verify Signed-Out State", 2, 0, 0.0, 1.5, 1, 2, 1.5, 2.0, 2.0, 2.0, 2.331002331002331, 0.2913752913752914, 0.34828452797202797], "isController": false}, {"data": ["Get Mars Profile Details", 2, 0, 0.0, 22.5, 20, 25, 22.5, 25.0, 25.0, 25.0, 2.247191011235955, 3.6725333567415728, 0.9919241573033708], "isController": false}, {"data": ["A17b – Re-enable Listing", 2, 0, 0.0, 5.5, 5, 6, 5.5, 6.0, 6.0, 6.0, 2.304147465437788, 0.4252772177419355, 1.1768253168202765], "isController": false}, {"data": ["Sign in to Mars", 2, 0, 0.0, 58.5, 55, 62, 58.5, 62.0, 62.0, 62.0, 2.1052631578947367, 1.011513157894737, 0.6188322368421053], "isController": false}, {"data": ["A3 - Add Language", 2, 0, 0.0, 5.5, 5, 6, 5.5, 6.0, 6.0, 6.0, 2.288329519450801, 0.46258223684210525, 1.2045015732265447], "isController": false}, {"data": ["A16 - View Listing", 2, 0, 0.0, 5.5, 5, 6, 5.5, 6.0, 6.0, 6.0, 2.2962112514351323, 2.2984536452353614, 1.1234392939150402], "isController": false}, {"data": ["A8 - Delete Skill", 2, 0, 0.0, 5.0, 5, 5, 5.0, 5.0, 5.0, 5.0, 2.2962112514351323, 0.4350243972445465, 1.3633754305396097], "isController": false}, {"data": ["A18 – Delete Listing", 2, 0, 0.0, 7.0, 7, 7, 7.0, 7.0, 7.0, 7.0, 2.304147465437788, 0.47478038594470046, 1.190326180875576], "isController": false}, {"data": ["A7 - Update Skill", 2, 0, 0.0, 6.0, 6, 6, 6.0, 6.0, 6.0, 6.0, 2.2909507445589923, 0.4631121134020619, 1.3602520045819015], "isController": false}, {"data": ["A4 - Update Language", 2, 0, 0.0, 6.5, 6, 7, 6.5, 7.0, 7.0, 7.0, 2.285714285714286, 0.4799107142857143, 1.3125], "isController": false}, {"data": ["A17a – Disable Listing", 2, 0, 0.0, 6.0, 5, 7, 6.0, 7.0, 7.0, 7.0, 2.2988505747126435, 0.4265445402298851, 1.1741199712643677], "isController": false}, {"data": ["A6 - Add Skill", 2, 0, 0.0, 4.0, 4, 4, 4.0, 4.0, 4.0, 4.0, 2.293577981651376, 0.46364320527522934, 1.2878977924311927], "isController": false}, {"data": ["A13 - Update Description", 2, 0, 0.0, 5.5, 5, 6, 5.5, 6.0, 6.0, 6.0, 2.285714285714286, 0.49107142857142855, 1.2946428571428572], "isController": false}, {"data": ["A14 - Delete Education", 2, 0, 0.0, 5.0, 5, 5, 5.0, 5.0, 5.0, 5.0, 2.2962112514351323, 0.4888418484500574, 1.206407864523536], "isController": false}, {"data": ["A12 - Delete Certification", 2, 0, 0.0, 4.5, 4, 5, 4.5, 5.0, 5.0, 5.0, 2.2909507445589923, 0.4787729095074456, 1.2125930698739977], "isController": false}, {"data": ["A10 - Update Education", 2, 0, 0.0, 6.5, 6, 7, 6.5, 7.0, 7.0, 7.0, 2.2909507445589923, 0.48772193585337914, 1.5660796105383734], "isController": false}]}, function(index, item){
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
    createTable($("#top5ErrorsBySamplerTable"), {"supportsControllersDiscrimination": false, "overall": {"data": ["Total", 44, 0, "", "", "", "", "", "", "", "", "", ""], "isController": false}, "titles": ["Sample", "#Samples", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors"], "items": [{"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}]}, function(index, item){
        return item;
    }, [[0, 0]], 0);

});
