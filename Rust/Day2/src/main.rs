use std::cmp::Ordering;
use std::fs::File;
use std::io::{self, BufRead};
use std::path::Path;
use std::time::Instant;

fn main() {
    println!("START");

    let mut timer = Instant::now();

    match read_lines("./day2.txt") {
        Ok(lines) => {
            let raw_data: Vec<String> = lines.map_while(Result::ok).collect();
            let waypoints: [char; 6] = ['r', 'o', 'y', 'g', 'b', 'v'];

            println!("Data loaded in {:?}", timer.elapsed());
            timer = Instant::now();

            let mut total_count: usize = 0;
            let mut current_char = waypoints[0];
            for c in raw_data[0].chars() {
                total_count += count_to_next(&current_char, &c, &waypoints);
                current_char = c;
            }
            let answer1 = total_count;

            println!("{} in {:?}", answer1, timer.elapsed());
            timer = Instant::now();

            let mut used: usize = 0;
            let mut total_dist: usize = 0;
            let mut current_char: char = waypoints[0];
            let mut last_char: char = waypoints[0];

            while used < waypoints.len() {
                let dist_first = count_to_next(&last_char, &current_char, &waypoints);
                let dist_rest = waypoints.len();

                let current_count = raw_data[0].chars().filter(|o| *o == current_char).count();
                if current_count > 0 {
                    total_dist += dist_first + (dist_rest * (current_count - 1));
                    last_char = current_char;
                }
                used += 1;
                current_char = get_next_longest(&current_char, &waypoints);
            }

            let answer2 = total_dist;

            println!("{} in {:?}", answer2, timer.elapsed());
        }
        Err(e) => {
            eprintln!("Failed to open file {e}");
        }
    }

    println!("END");
}

fn count_to_next(current: &char, next: &char, waypoints: &[char; 6]) -> usize {
    let current_index = waypoints.iter().position(|o| *o == *current).unwrap();
    let next_index = waypoints.iter().position(|o| *o == *next).unwrap();

    match next_index.cmp(&current_index) {
        Ordering::Less => return (waypoints.len() - 1 - current_index) + (next_index + 1),
        Ordering::Equal => return waypoints.len(),
        Ordering::Greater => return next_index - current_index,
    }
}

fn get_next_longest(current: &char, waypoints: &[char; 6]) -> char {
    let mut current_index = waypoints.iter().position(|o| *o == *current).unwrap();
    if current_index == 0 {
        current_index = waypoints.len();
    }
    let next_index = current_index - 1;
    return waypoints[next_index];
}

fn read_lines<P>(filename: P) -> io::Result<io::Lines<io::BufReader<File>>>
where
    P: AsRef<Path>,
{
    let file = File::open(filename)?;
    Ok(io::BufReader::new(file).lines())
}
