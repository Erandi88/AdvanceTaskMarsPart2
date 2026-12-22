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
    createTable($("#statisticsTable"), {"supportsControllersDiscrimination": true, "overall": {"data": ["Total", 44, 0, 0.0, 9.363636363636369, 1, 61, 6.0, 21.5, 45.25, 61.0, 39.07637655417407, 27.771321325488458, 20.5789298401421], "isController": false}, "titles": ["Label", "#Samples", "FAIL", "Error %", "Average", "Min", "Max", "Median", "90th pct", "95th pct", "99th pct", "Transactions/s", "Received", "Sent"], "items": [{"data": ["A9 - Add Education", 2, 0, 0.0, 3.5, 3, 4, 3.5, 4.0, 4.0, 4.0, 2.28310502283105, 0.4615261130136986, 1.4715325342465753], "isController": false}, {"data": ["A5 - Delete Language", 2, 0, 0.0, 4.0, 4, 4, 4.0, 4.0, 4.0, 4.0, 2.277904328018223, 0.43378060933940776, 1.194565062642369], "isController": false}, {"data": ["A19 – Search by Category", 2, 0, 0.0, 21.5, 20, 23, 21.5, 23.0, 23.0, 23.0, 2.293577981651376, 16.585883744266056, 1.5297985951834863], "isController": false}, {"data": ["A15 - Create Share Skill Listing", 2, 0, 0.0, 11.0, 8, 14, 11.0, 14.0, 14.0, 14.0, 2.288329519450801, 0.5005720823798627, 2.2145845251716247], "isController": false}, {"data": ["A11 - Add Certification.", 2, 0, 0.0, 3.5, 3, 4, 3.5, 4.0, 4.0, 4.0, 2.288329519450801, 0.46258223684210525, 1.3676344393592677], "isController": false}, {"data": ["Open Mars Home", 2, 0, 0.0, 15.5, 6, 25, 15.5, 25.0, 25.0, 25.0, 2.1164021164021167, 4.059193121693122, 0.250082671957672], "isController": false}, {"data": ["A20 - Verify Signed-Out State", 2, 0, 0.0, 1.5, 1, 2, 1.5, 2.0, 2.0, 2.0, 2.3557126030624262, 0.2944640753828033, 0.35197659010600707], "isController": false}, {"data": ["Get Mars Profile Details", 2, 0, 0.0, 16.5, 15, 18, 16.5, 18.0, 18.0, 18.0, 2.2246941045606228, 3.6357671718576197, 0.9819938820912124], "isController": false}, {"data": ["A17b – Re-enable Listing", 2, 0, 0.0, 5.5, 5, 6, 5.5, 6.0, 6.0, 6.0, 2.3228803716608595, 0.428734756097561, 1.1863930023228804], "isController": false}, {"data": ["Sign in to Mars", 2, 0, 0.0, 56.5, 52, 61, 56.5, 61.0, 61.0, 61.0, 2.070393374741201, 0.9947593167701864, 0.6085824275362319], "isController": false}, {"data": ["A3 - Add Language", 2, 0, 0.0, 6.5, 5, 8, 6.5, 8.0, 8.0, 8.0, 2.2624434389140275, 0.45734940610859726, 1.1908759898190044], "isController": false}, {"data": ["A16 - View Listing", 2, 0, 0.0, 5.5, 4, 7, 5.5, 7.0, 7.0, 7.0, 2.314814814814815, 2.3170753761574074, 1.1325412326388888], "isController": false}, {"data": ["A8 - Delete Skill", 2, 0, 0.0, 4.0, 4, 4, 4.0, 4.0, 4.0, 4.0, 2.280501710376283, 0.4320481755986317, 1.354047890535918], "isController": false}, {"data": ["A18 – Delete Listing", 2, 0, 0.0, 7.0, 6, 8, 7.0, 8.0, 8.0, 8.0, 2.3228803716608595, 0.47864038908246226, 1.2000036295005807], "isController": false}, {"data": ["A7 - Update Skill", 2, 0, 0.0, 6.0, 6, 6, 6.0, 6.0, 6.0, 6.0, 2.2753128555176336, 0.4599509385665529, 1.350967007963595], "isController": false}, {"data": ["A4 - Update Language", 2, 0, 0.0, 7.0, 7, 7, 7.0, 7.0, 7.0, 7.0, 2.2675736961451247, 0.4761018990929705, 1.3020833333333333], "isController": false}, {"data": ["A17a – Disable Listing", 2, 0, 0.0, 6.0, 6, 6, 6.0, 6.0, 6.0, 6.0, 2.317497103128621, 0.4300043453070684, 1.183643539976825], "isController": false}, {"data": ["A6 - Add Skill", 2, 0, 0.0, 4.0, 4, 4, 4.0, 4.0, 4.0, 4.0, 2.280501710376283, 0.4609998574686431, 1.2805551596351197], "isController": false}, {"data": ["A13 - Update Description", 2, 0, 0.0, 5.5, 4, 7, 5.5, 7.0, 7.0, 7.0, 2.2909507445589923, 0.49219644902634596, 1.2976088201603666], "isController": false}, {"data": ["A14 - Delete Education", 2, 0, 0.0, 4.0, 4, 4, 4.0, 4.0, 4.0, 4.0, 2.285714285714286, 0.48660714285714285, 1.2008928571428572], "isController": false}, {"data": ["A12 - Delete Certification", 2, 0, 0.0, 4.5, 4, 5, 4.5, 5.0, 5.0, 5.0, 2.288329519450801, 0.47822511441647597, 1.2112056636155606], "isController": false}, {"data": ["A10 - Update Education", 2, 0, 0.0, 7.0, 7, 7, 7.0, 7.0, 7.0, 7.0, 2.277904328018223, 0.4849444760820045, 1.5571611617312073], "isController": false}]}, function(index, item){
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
