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
    createTable($("#statisticsTable"), {"supportsControllersDiscrimination": true, "overall": {"data": ["Total", 220, 0, 0.0, 9.854545454545459, 1, 94, 5.0, 17.900000000000006, 57.849999999999966, 85.15999999999997, 116.95906432748538, 79.18411084529505, 61.606505017278046], "isController": false}, "titles": ["Label", "#Samples", "FAIL", "Error %", "Average", "Min", "Max", "Median", "90th pct", "95th pct", "99th pct", "Transactions/s", "Received", "Sent"], "items": [{"data": ["A9 - Add Education", 10, 0, 0.0, 3.8999999999999995, 3, 5, 4.0, 4.9, 5.0, 5.0, 6.161429451632778, 1.245523336414048, 3.9712338262476896], "isController": false}, {"data": ["A5 - Delete Language", 10, 0, 0.0, 4.4, 4, 5, 4.0, 5.0, 5.0, 5.0, 6.150061500615006, 1.1711542896678968, 3.225178736162362], "isController": false}, {"data": ["A19 – Search by Category", 10, 0, 0.0, 25.8, 16, 55, 22.0, 53.2, 55.0, 55.0, 6.325110689437065, 45.73969204617331, 4.218799414927261], "isController": false}, {"data": ["A15 - Create Share Skill Listing", 10, 0, 0.0, 10.0, 5, 29, 6.5, 28.200000000000003, 29.0, 29.0, 6.191950464396285, 1.3544891640866874, 5.992405185758514], "isController": false}, {"data": ["A11 - Add Certification.", 10, 0, 0.0, 3.5999999999999996, 3, 4, 4.0, 4.0, 4.0, 4.0, 6.188118811881188, 1.2509185488861385, 3.698367883663366], "isController": false}, {"data": ["Open Mars Home", 10, 0, 0.0, 6.4, 3, 30, 4.0, 27.500000000000007, 30.0, 30.0, 5.88235294117647, 11.28216911764706, 0.6950827205882353], "isController": false}, {"data": ["A20 - Verify Signed-Out State", 10, 0, 0.0, 1.7000000000000004, 1, 3, 2.0, 2.9000000000000004, 3.0, 3.0, 6.55307994757536, 0.8191349934469201, 0.9791222968545216], "isController": false}, {"data": ["Get Mars Profile Details", 10, 0, 0.0, 13.700000000000001, 11, 18, 13.0, 17.8, 18.0, 18.0, 6.0606060606060606, 5.421993371212121, 2.675189393939394], "isController": false}, {"data": ["A17b – Re-enable Listing", 10, 0, 0.0, 5.9, 4, 9, 5.0, 8.9, 9.0, 9.0, 6.3331222292590255, 1.1689063489550349, 3.2345927010766307], "isController": false}, {"data": ["Sign in to Mars", 10, 0, 0.0, 69.4, 58, 86, 68.5, 85.6, 86.0, 86.0, 5.7770075101097635, 2.7756715771230502, 1.7110999783362217], "isController": false}, {"data": ["A3 - Add Language", 10, 0, 0.0, 4.5, 3, 9, 3.5, 8.9, 9.0, 9.0, 6.12369871402327, 1.2378961267605633, 3.2233140691977953], "isController": false}, {"data": ["A16 - View Listing", 10, 0, 0.0, 5.3, 4, 11, 5.0, 10.400000000000002, 11.0, 11.0, 6.289308176100629, 6.29483588836478, 3.077093160377358], "isController": false}, {"data": ["A8 - Delete Skill", 10, 0, 0.0, 3.8999999999999995, 3, 5, 4.0, 5.0, 5.0, 5.0, 6.161429451632778, 1.1673020640788663, 3.6583487369069623], "isController": false}, {"data": ["A18 – Delete Listing", 10, 0, 0.0, 7.9, 5, 11, 7.5, 11.0, 11.0, 11.0, 6.341154090044388, 1.3066245244134433, 3.2758501109701967], "isController": false}, {"data": ["A7 - Update Skill", 10, 0, 0.0, 6.1, 5, 7, 6.0, 7.0, 7.0, 7.0, 6.150061500615006, 1.2432253228782288, 3.6515990159901603], "isController": false}, {"data": ["A4 - Update Language", 10, 0, 0.0, 6.6000000000000005, 5, 8, 6.0, 8.0, 8.0, 8.0, 6.134969325153374, 1.2881039110429449, 3.5228144171779143], "isController": false}, {"data": ["A17a – Disable Listing", 10, 0, 0.0, 5.800000000000001, 4, 9, 5.5, 8.9, 9.0, 9.0, 6.313131313131313, 1.1713817866161615, 3.2243824968434343], "isController": false}, {"data": ["A6 - Add Skill", 10, 0, 0.0, 3.7999999999999994, 3, 5, 4.0, 5.0, 5.0, 5.0, 6.150061500615006, 1.2432253228782288, 3.4534036746617467], "isController": false}, {"data": ["A13 - Update Description", 10, 0, 0.0, 13.600000000000001, 3, 94, 5.0, 85.20000000000003, 94.0, 94.0, 6.191950464396285, 1.3242550309597523, 3.507159442724458], "isController": false}, {"data": ["A14 - Delete Education", 10, 0, 0.0, 4.0, 3, 5, 4.0, 5.0, 5.0, 5.0, 6.1804697156983925, 1.3157640605686032, 3.2471608467243507], "isController": false}, {"data": ["A12 - Delete Certification", 10, 0, 0.0, 4.0, 3, 5, 4.0, 4.9, 5.0, 5.0, 6.188118811881188, 1.2932201423267327, 3.2753519492574257], "isController": false}, {"data": ["A10 - Update Education", 10, 0, 0.0, 6.5, 5, 9, 6.5, 8.8, 9.0, 9.0, 6.161429451632778, 1.3117105668515094, 4.211914664202095], "isController": false}]}, function(index, item){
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
    createTable($("#top5ErrorsBySamplerTable"), {"supportsControllersDiscrimination": false, "overall": {"data": ["Total", 220, 0, "", "", "", "", "", "", "", "", "", ""], "isController": false}, "titles": ["Sample", "#Samples", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors"], "items": [{"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}]}, function(index, item){
        return item;
    }, [[0, 0]], 0);

});
